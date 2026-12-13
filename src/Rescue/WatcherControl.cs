using UnityEngine;
namespace Baiye.Resurrection.Rescue {
 public sealed class WatcherControl : KMonoBehaviour,ISidescreenButtonControl {
  WatcherStation Station=>GetComponent<WatcherStation>();
  public string SidescreenTitle=>ChamberStrings.T("守望者救援","Watcher rescue");
  public string SidescreenButtonText {
   get {
    if(Station==null)return ChamberStrings.T("安全释放站内对象","Release held object");
    if(Station.Phase==WatcherPhase.Outbound||Station.Phase==WatcherPhase.OutboundFallback)
     return ChamberStrings.T("取消出动：","Cancel dispatch: ")+ObjectLabel(Station.DispatchTarget);
    var patient=Station.ReleaseCandidate;
    return patient==null?ChamberStrings.T("无可释放对象","No object to release"):
     ChamberStrings.T("安全释放：","Release safely: ")+ObjectLabel(patient);
   }
  }
  public string SidescreenButtonTooltip {
   get {
    if(Station==null)return "";
    if(Station.Phase==WatcherPhase.Outbound||Station.Phase==WatcherPhase.OutboundFallback)
     return ChamberStrings.T("取消当前目标的出动后，无人机返航：","Cancel the dispatch for the current target and return the drone home: ")+ObjectLabel(Station.DispatchTarget);
    var patient=Station.ReleaseCandidate;
    if(patient==null)return Station.ReleaseBlockReason;
    var type=patient.HasTag(GameTags.Corpse)?ChamberStrings.T("遗体","body"):ChamberStrings.T("伤员","patient");
    string other=Station.LivingObject!=null&&Station.CorpseObject!=null
     ?ChamberStrings.T("另一对象会留在站内。","The other object remains in the station."):"";
    string result=ChamberStrings.T("将安全释放","Safely release")+" "+type+" "+patient.GetProperName()+ChamberStrings.T("到相邻安全地面；不会治疗对象。"," onto adjacent safe floor; this does not treat the patient.")+other;
    if(!Station.CanRelease)result+="\n"+Station.ReleaseBlockReason;
    return result;
   }
  }
  static string ObjectLabel(GameObject go) {
   if(go==null)return ChamberStrings.T("目标已不存在","target unavailable");
   return go.GetProperName()+" · "+(go.HasTag(GameTags.Corpse)?ChamberStrings.T("遗体","body"):ChamberStrings.T("伤员","patient"));
  }
  public bool SidescreenEnabled()=>Station!=null;
  public bool SidescreenButtonInteractable()=>Station!=null&&((Station.Phase==WatcherPhase.Outbound||Station.Phase==WatcherPhase.OutboundFallback)||Station.CanRelease);
  public void OnSidescreenButtonPressed(){if((Station.Phase==WatcherPhase.Outbound||Station.Phase==WatcherPhase.OutboundFallback))Station.CancelOutbound();else Station.ReleaseSafely();}
  public int HorizontalGroupID()=>-1; public int ButtonSideScreenSortOrder()=>90; public void SetButtonTextOverride(ButtonMenuTextOverride textOverride){}
 }
}
