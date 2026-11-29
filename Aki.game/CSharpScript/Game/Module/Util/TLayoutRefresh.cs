using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public delegate ILayoutItem<TItem> TLayoutRefresh<TItem>(object data, UUIItem uiItem, int index, int originalItemIndex);
