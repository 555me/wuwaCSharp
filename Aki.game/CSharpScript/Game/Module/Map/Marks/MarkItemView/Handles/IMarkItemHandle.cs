namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public interface IMarkItemHandle
{
	bool IsVisible { get; }

	bool IsVisibleDirty { get; }

	void Init();

	void Update();

	void ApplyModified();

	void SetVisible(bool active);

	void ResetVisibleState();

	void Dispose();

	void UpdateNoCheck();

	void ApplyModifiedNoCheck();
}
