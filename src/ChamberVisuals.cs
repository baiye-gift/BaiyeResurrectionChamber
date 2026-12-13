using UnityEngine;
using KSerialization;
using Baiye.Resurrection.Presentation;
namespace Baiye.Resurrection
{
    [SerializationConfig(MemberSerialization.OptIn)]
    public sealed class ChamberVisuals : KMonoBehaviour,ISim200ms
    {
        string current;
        GameObject effects;
        KBatchedAnimController effectAnim;
        GameObject door,fluid;
        KBatchedAnimController doorAnim,fluidAnim;
        public void Sim200ms(float dt)
        {
            var p=GetComponent<ChamberProcess>();if(p==null)return;
            var housing=GetComponent<KBatchedAnimController>();var patient=p.VisualPatient;
            float now=GameClock.Instance.GetTime();
            string selected=ChamberVisualState.Select(p.Model.Stage,patient!=null,p.Operational,p.Block!="",now-p.LastTreatmentTime<.6f,now-p.LastReleaseTime<1.2f);
            UpdateInstrumentMark(selected,p, housing,now);
            if(selected!=current)
            {
                current=selected;housing.Play(selected,KAnim.PlayMode.Loop);
                if(effectAnim!=null)effectAnim.Play("fx_"+selected,KAnim.PlayMode.Loop);
            }
            GetComponent<ChamberPatientVisual>().Show(patient,housing,p.HasStasis&&p.Operational,p.Carrier);
            if(door==null){door=Overlay("BaiyePodDoor",housing,"pod_door",out doorAnim);fluid=Overlay("BaiyePodFluid",housing,"pod_fluid",out fluidAnim);}
            SetLevel(door,doorAnim,housing,(float)p.Sequence.Door,-.001f);
            SetLevel(fluid,fluidAnim,housing,(float)p.Sequence.Fluid,0);
            if(patient==null&&selected!="release")
            {
                if(effects!=null)effects.SetActive(false);
                return;
            }
            if(effects==null)
            {
                effects=new GameObject("BaiyeChamberMedicalEffects");effects.SetActive(false);effects.transform.SetParent(transform,false);
                effectAnim=effects.AddComponent<KBatchedAnimController>();effectAnim.AnimFiles=housing.AnimFiles;effectAnim.animScale=housing.animScale;
                effectAnim.animWidth=housing.animWidth;effectAnim.animHeight=housing.animHeight;
                effectAnim.sceneLayer=Grid.SceneLayer.BuildingFront;effectAnim.initialAnim="fx_"+selected;effectAnim.initialMode=KAnim.PlayMode.Loop;
            }
            var point=housing.PositionIncludingOffset;point.z=Grid.GetLayerZ(Grid.SceneLayer.BuildingFront);
            effects.transform.SetPosition(point);effects.SetActive(true);effectAnim.SetDirty();
        }
        void UpdateInstrumentMark(string selected,ChamberProcess process,KBatchedAnimController housing,float now)
        {
            var marks=GetComponent<InstrumentMarks>();if(marks==null)return;
            int kind=selected=="reconstruct"?1:selected=="recover"?2:selected=="paused"?3:selected=="alarm"?4:selected=="release"?5:0;
            int step=selected=="reconstruct"?Mathf.FloorToInt(now*3)%6:selected=="recover"?Mathf.Clamp(Mathf.FloorToInt((float)(process.Model.RecoveryTime/TreatmentModel.RecoveryDuration*5)),0,5):0;
            if(!marks.Begin(kind*8+step))return;
            string symbol=selected=="reconstruct"?"light_blue":selected=="recover"?"light_green":selected=="paused"?"light_amber":selected=="alarm"?"light_red":null;
            if(symbol==null)return;
            bool found;var center=housing.GetSymbolTransform(symbol,out found).MultiplyPoint(Vector3.zero);
            if(!found){center=marks.Origin+new Vector3(0,3.75f,0);marks.ForgetState();}
            center.z=Grid.GetLayerZ(Grid.SceneLayer.FXFront2);
            const float width=.018f;
            if(selected=="reconstruct")
            {
                float x=(step-2.5f)*.045f;
                marks.DrawAt(center,new Color(.28f,.63f,1,1),width,x,-.045f,x,.045f);
                marks.DrawAt(center,new Color(.28f,.63f,1,1),width,x-.018f,-.025f,x,.0f,x+.018f,.025f);
            }
            else if(selected=="recover")
            {
                for(int i=0;i<5;i++)
                {
                    float x=(i-2)*.06f;var color=i<step?new Color(.2f,1,.57f,1):new Color(.15f,.34f,.3f,.9f);
                    marks.DrawAt(center,color,width,x,-.025f,x,.025f);
                }
            }
            else if(selected=="paused")
            {
                var color=new Color(1,.68f,.16f,1);
                marks.DrawAt(center,color,.028f,-.035f,-.045f,-.035f,.045f);
                marks.DrawAt(center,color,.028f,.035f,-.045f,.035f,.045f);
            }
            else if(selected=="alarm")
            {
                var color=new Color(1,.2f,.16f,1);
                marks.DrawAt(center,color,width,-.12f,0,-.055f,0);
                marks.DrawAt(center,color,width,.055f,0,.12f,0);
                marks.DrawAt(center,color,width,-.018f,-.025f,.018f,.025f);
            }
        }
        GameObject Overlay(string name,KBatchedAnimController housing,string clip,out KBatchedAnimController anim)
        {
            var obj=new GameObject(name);obj.SetActive(false);obj.transform.SetParent(transform,false);
            anim=obj.AddComponent<KBatchedAnimController>();anim.AnimFiles=housing.AnimFiles;anim.animScale=housing.animScale;
            anim.animWidth=housing.animWidth;anim.animHeight=housing.animHeight;anim.sceneLayer=Grid.SceneLayer.BuildingFront;
            anim.initialAnim=clip;anim.initialMode=KAnim.PlayMode.Paused;return obj;
        }
        static void SetLevel(GameObject obj,KBatchedAnimController anim,KBatchedAnimController housing,float level,float depth)
        {
            if(level<=0){obj.SetActive(false);return;}
            var point=housing.PositionIncludingOffset;point.z=Grid.GetLayerZ(Grid.SceneLayer.BuildingFront)+depth;
            obj.transform.SetPosition(point);obj.SetActive(true);anim.SetPositionPercent(Mathf.Clamp01(level));anim.SetDirty();
        }
        protected override void OnCleanUp()
        {
            if(effects!=null){effects.SetActive(false);Util.KDestroyGameObject(effects);}
            if(door!=null){door.SetActive(false);Util.KDestroyGameObject(door);}
            if(fluid!=null){fluid.SetActive(false);Util.KDestroyGameObject(fluid);}
            effects=null;effectAnim=null;base.OnCleanUp();
        }
    }
}
