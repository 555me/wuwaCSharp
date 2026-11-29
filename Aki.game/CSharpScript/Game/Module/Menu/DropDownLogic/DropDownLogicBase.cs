using System.Collections.Generic;

namespace CSharpScript.Game.Module.Menu.DropDownLogic;

public abstract class DropDownLogicBase
{
	public abstract IReadOnlyList<object> GetDropDownDataList();

	public abstract TableTextArgNew GetDataTextId(object data, MenuData menuData);

	public abstract void TriggerSelectChange(object data, MenuData menuData);

	public abstract int GetDefaultIndex(MenuData menuData);

	public virtual bool CanSelectChange(int curIndex, int newIndex, MenuData menuData)
	{
		return curIndex != newIndex;
	}
}
