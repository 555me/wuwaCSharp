using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeRoleSelectTitlePanel : UiPanelBase
{
	private class EComponents
	{
		public const int TxtElementName = 0;

		public const int SprElementLight = 1;

		public const int SprElementDark = 2;

		public const int PnlTypeLight = 3;

		public const int PnlTypeDark = 4;

		public const int TxtType = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeRoleSelectTitlePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeRoleSelectTitlePanel roverlikeRoleSelectTitlePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeRoleSelectTitlePanel.LightTagPanel = new RoverlikeRoleEelmentTagPanel();
					roverlikeRoleSelectTitlePanel.DarkTagPanel = new RoverlikeRoleEelmentTagPanel();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						roverlikeRoleSelectTitlePanel.LightTagPanel.CreateThenShowByActorAsync(((UActorComponent)roverlikeRoleSelectTitlePanel.GetItem(3)).GetOwner()),
						roverlikeRoleSelectTitlePanel.DarkTagPanel.CreateThenShowByActorAsync(((UActorComponent)roverlikeRoleSelectTitlePanel.GetItem(4)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private RoverlikeRoleEelmentTagPanel? LightTagPanel;

	private RoverlikeRoleEelmentTagPanel? DarkTagPanel;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		LightTagPanel = null;
		DarkTagPanel = null;
	}

	public void RefreshElement(bool isLight, Nullable cfg)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isLight);
		}
		UUISprite? sprite2 = GetSprite(2);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(!isLight);
		}
		UUIText text = GetText(0);
		if (text != null)
		{
			object value;
			RoverRogueRoleType val;
			if (!cfg.HasValue)
			{
				value = null;
			}
			else
			{
				val = cfg.GetValueOrDefault();
				value = val.Element;
			}
			if (!string.IsNullOrEmpty((string?)value))
			{
				LguiUtil instance = LguiUtil.Instance;
				val = cfg.Value;
				instance.SetLocalTextNew(text, val.Element);
			}
			else
			{
				text.SetText("", true);
			}
			val = cfg.Value;
			if (val.Id == 1)
			{
				((UUIItem)text).useChangeColor = false;
			}
			else
			{
				((UUIItem)text).useChangeColor = true;
			}
		}
		RoverlikeRoleEelmentTagPanel panel = (isLight ? LightTagPanel : DarkTagPanel);
		RoverlikeRoleEelmentTagPanel panel2 = (isLight ? DarkTagPanel : LightTagPanel);
		RefreshTagPanel(panel, cfg, 0);
		RefreshTagPanel(panel2, cfg, 1);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(isLight);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!isLight);
		}
	}

	private void RefreshTagPanel(RoverlikeRoleEelmentTagPanel? panel, Nullable cfg, int tagIndex)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (panel == null)
		{
			return;
		}
		if (cfg.HasValue)
		{
			RoverRogueRoleType value = cfg.Value;
			if (value.TagLength > tagIndex)
			{
				value = cfg.Value;
				Nullable val = value.Tag(tagIndex);
				panel.SetActive(visibility: true);
				object iconPath;
				DicStringString valueOrDefault;
				if (!val.HasValue)
				{
					iconPath = null;
				}
				else
				{
					valueOrDefault = val.GetValueOrDefault();
					iconPath = valueOrDefault.Key;
				}
				object textId;
				if (!val.HasValue)
				{
					textId = null;
				}
				else
				{
					valueOrDefault = val.GetValueOrDefault();
					textId = valueOrDefault.Value;
				}
				panel.Refresh((string?)iconPath, (string?)textId);
				return;
			}
		}
		panel.SetActive(visibility: false);
	}
}
