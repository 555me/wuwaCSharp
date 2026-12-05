public interface IDetailContent
{
	void SetUiActive(bool active);

	void Refresh(PhantomInteractDetailViewModel viewModel);

	void SetScrollListenerActive(bool active);
}
