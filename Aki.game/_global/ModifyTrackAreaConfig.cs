using Aki.TDConfigMgr.Quest;

public class ModifyTrackAreaConfig(int sourceOfAdd, ITrackAreaText trackConfig)
{
	public int SourceOfAdd = sourceOfAdd;

	public ITrackAreaText TrackConfig = trackConfig;

	public string ModifyTrackAreaText => PublicUtil.Instance.GetConfigTextByKey(TrackConfig.Tid);
}
