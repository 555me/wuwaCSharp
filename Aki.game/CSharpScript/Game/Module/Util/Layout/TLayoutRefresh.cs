using UnrealEngine;

namespace CSharpScript.Game.Module.Util.Layout;

public delegate ILayoutItem<TLayoutRefreshItem>? TLayoutRefresh<TLayoutRefreshItem>(object data, UUIItem uiItem, int index);
