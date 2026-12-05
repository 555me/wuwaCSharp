using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SilentAreaInfoItem : UiPanelBase
{
	private enum EChildComponent
	{
		ParentTitleText,
		SubItem,
		SubItemRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SilentAreaInfoItem _003C_003E4__this;

		private SilentAreaInfoSubItem _003CsubItemObj_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SilentAreaInfoItem silentAreaInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = silentAreaInfoItem.GetItem(1);
					_003CsubItemObj_003E5__2 = new SilentAreaInfoSubItem();
					UniTask val = _003CsubItemObj_003E5__2.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				silentAreaInfoItem.SubItems.Add(_003CsubItemObj_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsubItemObj_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsubItemObj_003E5__2 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private EInformationViewType CurrentShowType;

	private readonly List<SilentAreaInfoSubItem> SubItems = new List<SilentAreaInfoSubItem>();

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Initialize(AActor actor, ILevelPlayInformation config)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(CreateByActorAsync(actor), (Action)(() =>
		{
			UpdateItem(config);
		})));
	}

	public void SetCurrentShowType(EInformationViewType type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		CurrentShowType = type;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateItem(ILevelPlayInformation config)
	{
		UpdateTitleText(config.TidMainTitle);
		UpdateSubItems(config.SubTitles);
	}

	private void UpdateTitleText(string title)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(0);
		string text2 = (((int)CurrentShowType != 0) ? ConfigMultiTextLang.GetLocalTextNew(title, (string)null) : PublicUtil.Instance.GetConfigTextByKey(title));
		if (text != null)
		{
			text.SetText(text2, true);
		}
	}

	private void UpdateSubItems(List<IInformationSubTitle> subConfigs)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < subConfigs.Count; i++)
		{
			IInformationSubTitle config = subConfigs[i];
			if (i < SubItems.Count)
			{
				SilentAreaInfoSubItem silentAreaInfoSubItem = SubItems[i];
				silentAreaInfoSubItem.SetCurrentShowType(CurrentShowType);
				silentAreaInfoSubItem.UpdateItem(config);
			}
			else
			{
				UUIItem val = LguiUtil.Instance.CopyItem(GetItem(1), (USceneComponent?)(object)GetItem(2));
				SilentAreaInfoSubItem silentAreaInfoSubItem = new SilentAreaInfoSubItem();
				silentAreaInfoSubItem.SetCurrentShowType(CurrentShowType);
				silentAreaInfoSubItem.Initialize(((UActorComponent)val).GetOwner(), config);
				SubItems.Add(silentAreaInfoSubItem);
			}
		}
		for (int j = 0; j < SubItems.Count; j++)
		{
			SubItems[j].SetActive(j < subConfigs.Count);
		}
	}
}
