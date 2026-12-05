using UnrealEngine;

public class CommonLogData
{
	public string event_uuid = "";

	public string client_version = "";

	public string project_id = "Aki";

	public string platform = "";

	public virtual string event_id { get; set; } = "";

	public CommonLogData()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		event_uuid = ((object)UKismetGuidLibrary.NewGuid()/*cast due to constrained. prefix*/).ToString();
	}
}
