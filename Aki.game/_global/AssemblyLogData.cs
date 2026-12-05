public abstract class AssemblyLogData
{
	public int SendTimePeriod;

	public double SendTimeAccumulate;

	public abstract string AssemblyId { get; set; }

	public abstract CommonLogData AssemblyLogInfo { get; set; }

	public abstract void SetLogDataToAssembly(IUnitLogData unitLogData);

	public abstract bool CheckIsSend();

	public abstract void AfterSend();
}
