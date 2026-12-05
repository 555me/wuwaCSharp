public interface ISlotPresenter
{
	void Refresh(int position, IRoleSlotDisplayData data);

	void Reset(int position);

	void ResetAll();

	void ActivateDragData();

	void DestroyAll();

	void OnTick(float delta);

	void OnHandleLoadScene();

	void OnHandleReleaseScene();
}
