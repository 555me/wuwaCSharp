using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.WriteLetter;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Letter.View;

public class LetterBackupDisplayView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponent
	{
		public const int ItemTopBar = 0;

		public const int TxtName = 1;

		public const int ItemLetterPanel = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseWithBlackScreen_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LetterBackupDisplayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LetterBackupDisplayView letterBackupDisplayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = letterBackupDisplayView.BlackScreenSuppressor.Restore();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseWithBlackScreen_003Ed__12>(ref val2, ref this);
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
				letterBackupDisplayView.CloseMe();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LetterBackupDisplayView _003C_003E4__this;

		private ILetterBackupDisplayViewOpenParam _003Cparam_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LetterBackupDisplayView letterBackupDisplayView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0216;
				}
				letterBackupDisplayView.BlackScreenSuppressor.Suppress();
				_003Cparam_003E5__2 = NormalizeOpenParam(letterBackupDisplayView.OpenParam);
				if (_003Cparam_003E5__2 == null)
				{
					Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[LetterBackupDisplayView] OpenParam非法或缺失", new ReadOnlySpan<(string, object)>(("OpenParam", (object)letterBackupDisplayView.OpenParam?.ToString())));
					letterBackupDisplayView.CloseMe();
				}
				else
				{
					Nullable config = ConfigWriteLetterById.GetConfig(_003Cparam_003E5__2.LetterId, true);
					int num2;
					if (config.HasValue)
					{
						object value;
						if (!config.HasValue)
						{
							value = null;
						}
						else
						{
							WriteLetter valueOrDefault = config.GetValueOrDefault();
							value = valueOrDefault.Title;
						}
						num2 = ((!string.IsNullOrEmpty((string?)value)) ? 1 : 0);
					}
					else
					{
						num2 = 0;
					}
					bool flag = (byte)num2 != 0;
					UUIItem item = letterBackupDisplayView.GetItem(0);
					if (item != null)
					{
						letterBackupDisplayView.CaptionItem = new PopupCaptionItem(item);
						if (flag)
						{
							letterBackupDisplayView.CaptionItem.SetTitleLocalText(BuildLetterTitleTid(_003Cparam_003E5__2.LetterId));
						}
						else
						{
							letterBackupDisplayView.CaptionItem.SetTitleLocalText("Text_LetterBackupDisplay_Title");
						}
						letterBackupDisplayView.CaptionItem.SetHelpBtnActive(state: false);
						letterBackupDisplayView.CaptionItem.SetCloseCallBack(letterBackupDisplayView.OnClickClose);
					}
					UUIText text = letterBackupDisplayView.GetText(1);
					if (text != null)
					{
						if (flag)
						{
							LguiUtil.Instance.SetLocalTextNew(text, BuildLetterTitleTid(_003Cparam_003E5__2.LetterId));
						}
						else
						{
							LguiUtil.Instance.SetLocalTextNew(text, "Text_LetterBackupDisplay_Title");
						}
					}
					UUIItem item2 = letterBackupDisplayView.GetItem(2);
					if (item2 != null)
					{
						letterBackupDisplayView.InnerLetterPanel = new LetterPanel();
						UniTask val2 = letterBackupDisplayView.InnerLetterPanel.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_0216;
					}
					Log.Instance.Error((ELogModule)112, (ELogAuthor)7, "[LetterBackupDisplayView] 信件面板parent缺失", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_0216:
				val.GetResult();
				IReadOnlyList<ITalkItem> items;
				if (_003Cparam_003E5__2.Items != null)
				{
					items = _003Cparam_003E5__2.Items;
				}
				else
				{
					IReadOnlySet<string> readOnlySet = WriteLetterModel.Instance?.GetLetterContentKeys(_003Cparam_003E5__2.LetterId);
					items = ((readOnlySet == null || readOnlySet.Count <= 0) ? (WriteLetterController.Instance.CollectDisplayTalkItemsByLetterId(_003Cparam_003E5__2.LetterId) ?? new List<ITalkItem>()) : BuildSyntheticTalkItems(readOnlySet));
				}
				ELetterStyle value2 = _003Cparam_003E5__2.LetterStyle ?? WriteLetterController.Instance.GetLetterStyleByLetterId(_003Cparam_003E5__2.LetterId);
				letterBackupDisplayView.InnerLetterPanel.ShowReadOnly(items, value2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparam_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparam_003E5__2 = null;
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

	private const string LETTER_BACKUP_TITLE_TID = "Text_LetterBackupDisplay_Title";

	private PopupCaptionItem? CaptionItem;

	private LetterPanel? InnerLetterPanel;

	private readonly LetterBlackScreenSuppressor BlackScreenSuppressor = new LetterBlackScreenSuppressor();

	private static string BuildLetterTitleTid(int letterId)
	{
		return $"WriteLetter_{letterId}_Title";
	}

	private static List<ITalkItem> BuildSyntheticTalkItems(IReadOnlySet<string>? keys)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		if (keys == null || keys.Count == 0)
		{
			return new List<ITalkItem>();
		}
		List<ITalkItem> list = new List<ITalkItem>();
		int num = 0;
		foreach (string key in keys)
		{
			list.Add(new ITalkItem
			{
				Id = num,
				Name = "",
				TidTalk = key,
				Options = new List<ITalkOption>(),
				Actions = new List<ActionInfo>()
			});
			num++;
		}
		return list;
	}

	private static ILetterBackupDisplayViewOpenParam? NormalizeOpenParam(object? raw)
	{
		if (raw is int letterId)
		{
			return new LetterBackupDisplayViewOpenParam
			{
				LetterId = letterId
			};
		}
		if (raw is ILetterBackupDisplayViewOpenParam letterBackupDisplayViewOpenParam)
		{
			return new LetterBackupDisplayViewOpenParam
			{
				LetterId = letterBackupDisplayViewOpenParam.LetterId,
				Items = letterBackupDisplayViewOpenParam.Items,
				LetterStyle = letterBackupDisplayViewOpenParam.LetterStyle
			};
		}
		return null;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickClose()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CloseWithBlackScreen());
	}

	[AsyncStateMachine(typeof(_003CCloseWithBlackScreen_003Ed__12))]
	private UniTask CloseWithBlackScreen()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseWithBlackScreen_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseWithBlackScreen_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(BlackScreenSuppressor.Restore());
	}
}
