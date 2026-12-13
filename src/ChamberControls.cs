using System;
using UnityEngine;
namespace Baiye.Resurrection
{
    public sealed class ChamberControl : KMonoBehaviour,ISidescreenButtonControl
    {
        public const int Count=3;
        [SerializeField] public int Choice;
        ChamberProcess Process=>GetComponent<ChamberProcess>();
        public string SidescreenTitle=>ChamberStrings.T("生命重建与康复","Reconstruction and recovery");
        public string SidescreenButtonText=>Choice==0?ChamberStrings.T("选择病人 → ","Select patient → ")+(Process.Occupied?Process.PatientName:Process.TargetName):Choice==1?ChamberStrings.T("安排入仓","Request admission"):ExitActionText();
        string ExitActionText()
        {
            if(Process.HasStasis)
            {
                var remaining=Math.Max(0,TreatmentModel.RecoveryDuration-Process.Model.RecoveryTime);
                var cycles=(int)Math.Ceiling(remaining/600d);
                return ChamberStrings.T("紧急出仓 · 尚欠 ","Emergency discharge · ")+cycles+ChamberStrings.T(" 周期康复"," cycles recovery");
            }
            if(Process.Requested&&!Process.HasBody)return ChamberStrings.T("取消入仓预约","Cancel admission request");
            if(Process.HasBody)return ChamberStrings.T("退回遗体并取消治疗","Return corpse and cancel treatment");
            return ChamberStrings.T("取消治疗","Cancel treatment");
        }
        public string SidescreenButtonTooltip
        {
            get
            {
                if(Choice==0)return ChamberStrings.T("循环选择本世界仍存在的普通复制人遗体，或紧急出仓后需要继续康复的人；已被其他仓领取者跳过。选择后点击安排入仓。","Cycle existing standard corpses or recovering patients in this world. Claimed patients are excluded. Then request admission.");
                if(Choice==1)return ChamberStrings.T("遗体由复制人搬入，恢复期病人自行走回。重建启动需医生、全量金属/塑料及一周期康复补给。","A duplicant carries the selected corpse; a recovering patient walks back. Startup requires a doctor, all repair materials and one cycle of recovery stock.");
                if(Process.HasStasis)
                {
                    var remaining=Math.Max(0,TreatmentModel.RecoveryDuration-Process.Model.RecoveryTime);
                    var food=Math.Max(0,Process.Model.NutritionTarget-Process.Model.NutritionPaid);
                    return ChamberStrings.T("紧急出仓将释放 ","Emergency discharge releases ")+Process.PatientName+
                        ChamberStrings.T("，保留康复欠额并造成严重虚弱。剩余康复："," with recovery debt and severe weakness. Recovery remaining: ")+remaining.ToString("0")+
                        ChamberStrings.T(" 秒；尚未支付营养："," s; unpaid nutrition: ")+food.ToString("0")+
                        ChamberStrings.T(" kcal。已用水、氧气、金属、塑料和营养均不返还。"," kcal. Used water, oxygen, metal, plastic and food are not refunded.");
                }
                if(Process.Requested&&!Process.HasBody)return ChamberStrings.T("取消入仓预约并停止配送；目标遗体不会被删除。","Cancel admission and stop delivery; the target corpse is not deleted.");
                return ChamberStrings.T("取消治疗并退回站内遗体。已用材料不会返还；如需移除建筑，请先确认舱内已空。","Cancel treatment and return the stored corpse. Used materials are not refunded; empty the chamber before demolition.");
            }
        }
        public bool SidescreenEnabled()=>Process!=null;
        public bool SidescreenButtonInteractable()=>Process!=null&&(Choice==0?!Process.Occupied:Choice==1?!Process.Occupied&&Process.Target!=null:Process.Occupied&&(!Process.HasStasis||PatientTransfer.ExitCell(gameObject)!=Grid.InvalidCell));
        public void OnSidescreenButtonPressed()
        {
            if(!SidescreenButtonInteractable())return;
            if(Choice==0)Process.CycleTarget();else if(Choice==1)Process.Request();else Process.Cancel();
        }
        public int HorizontalGroupID()=>-1;
        public int ButtonSideScreenSortOrder()=>90;
        public void SetButtonTextOverride(ButtonMenuTextOverride textOverride){}
    }
}
