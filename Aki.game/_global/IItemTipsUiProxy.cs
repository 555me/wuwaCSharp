using Cysharp.Threading.Tasks;

public interface IItemTipsUiProxy
{
	void SetActive(bool visibility);

	UniTask PlayCloseSequence();
}
