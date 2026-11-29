using System;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class ChatContentBase : UiPanelBase
{
	protected readonly ChatContentData ChatContentData;

	private readonly Action<ChatContentBase>? OnLoadedCallback;

	public ChatContentBase(string resourceId, UUIItem parentItem, ChatContentData chatContentData, Action<ChatContentBase>? onLoaded = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		ChatContentData = chatContentData;
		OnLoadedCallback = onLoaded;
		UniTaskExtensions.ContinueWith(CreateThenShowByResourceIdAsync(resourceId, parentItem, usePool: true), (Action)(() =>
		{
			OnLoadedCallback?.Invoke(this);
		}));
	}
}
