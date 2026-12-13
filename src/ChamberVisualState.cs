namespace Baiye.Resurrection
{
    // Rendering follows the real occupant and paid treatment, not a reservation.
    public static class ChamberVisualState
    {
        public static string Select(TreatmentStage stage,bool patientPresent,bool operational,bool blocked,bool recentlyPaid,bool releasing)
        {
            if(releasing&&!patientPresent)return "release";
            if(!patientPresent)return "idle";
            if(!operational)return "paused";
            if(blocked)return "alarm";
            if(stage==TreatmentStage.Rebuilding)return recentlyPaid?"reconstruct":"paused";
            if(stage==TreatmentStage.Recovering)return recentlyPaid?"recover":"alarm";
            return "loaded";
        }
    }
}
