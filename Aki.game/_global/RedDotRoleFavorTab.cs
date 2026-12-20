using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

public class RedDotRoleFavorTab : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RoleLangCustomFuncClicked, OnRoleLangCustomFuncClicked);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RoleLangCustomFuncClicked, OnRoleLangCustomFuncClicked);
	}

	private void OnRoleLangCustomFuncClicked(int roleId)
	{
		EventCheckWithUid(roleId);
	}

	protected override bool OnCheck(int roleId = 0)
	{
		return ((ServerStorageBoolean)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)58)).Get() != true;
	}
}
