using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public delegate TItem TDynamicScrollViewCreate<TItem, TData>(TData data, UUIItem uiItem, int index);
