public interface IViewExtension
{
	bool ShouldActivate();

	void OnViewStart();

	void OnViewRefresh();

	void OnDetach();

	IEnterGateResult? ContributeEnterGate()
	{
		return null;
	}
}
