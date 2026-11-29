using Cysharp.Threading.Tasks;

public interface IPinballChapterItem
{
	void SetGray(bool isSetGray);

	void Refresh(PinballChapterData data);

	UniTask PlayUnlockTweenAsync();
}
