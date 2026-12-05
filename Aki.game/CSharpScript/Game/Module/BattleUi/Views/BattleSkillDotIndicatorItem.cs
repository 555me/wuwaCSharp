using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillDotIndicatorItem : UiPanelBase
{
	private enum EChildType
	{
		Dot1,
		Dot2,
		Dot3
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleSkillDotIndicatorItem _003C_003E4__this;

		private int _003Ci_003E5__2;

		private SkillButtonDotIndicator _003CdotLogic_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleSkillDotIndicatorItem battleSkillDotIndicatorItem = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Ci_003E5__2 = 0;
					goto IL_00cb;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_009a;
				IL_009a:
				val.GetResult();
				battleSkillDotIndicatorItem.DotViews.Add(_003CdotLogic_003E5__3);
				_003CdotLogic_003E5__3 = null;
				_003Ci_003E5__2++;
				goto IL_00cb;
				IL_00cb:
				if (_003Ci_003E5__2 <= 2)
				{
					UUIItem item = battleSkillDotIndicatorItem.GetItem(_003Ci_003E5__2);
					_003CdotLogic_003E5__3 = new SkillButtonDotIndicator();
					UniTask val2 = _003CdotLogic_003E5__3.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_009a;
				}
				battleSkillDotIndicatorItem.SetUiActive(battleSkillDotIndicatorItem.IsActive);
				battleSkillDotIndicatorItem.SetCount(battleSkillDotIndicatorItem.CurrentCount, force: true);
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

	private readonly List<SkillButtonDotIndicator> DotViews = new List<SkillButtonDotIndicator>();

	private string IconPath = "";

	private int LoadHandleId;

	private bool IsEnable;

	private bool IsActive;

	private int CurrentCount;

	public bool IsComponentActive => IsActive;

	private string GetResourceId()
	{
		return "UiItem_LuhesSkillPoint";
	}

	public BattleSkillDotIndicatorItem(UUIItem parentItem)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateByResourceIdAsync(GetResourceId(), parentItem));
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
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		IsEnable = true;
		SetIconPath(IconPath, force: true);
	}

	public void SetComponentActive(bool bShow)
	{
		if (IsActive != bShow)
		{
			SetUiActive(bShow);
		}
		IsActive = bShow;
	}

	public void SetCount(int num, bool force = false)
	{
		if (CurrentCount == num && !force)
		{
			return;
		}
		CurrentCount = num;
		if (GetActive() || force)
		{
			for (int i = 0; i < DotViews.Count; i++)
			{
				DotViews[i].SetDotState(i < num, force);
			}
		}
	}

	public void SetIconPath(string iconPath, bool force = false)
	{
		if (IconPath == iconPath && !force)
		{
			return;
		}
		IconPath = iconPath;
		if (!IsEnable)
		{
			return;
		}
		if (LoadHandleId != 0)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadHandleId);
			LoadHandleId = 0;
		}
		if (StringUtils.IsEmpty(IconPath))
		{
			foreach (SkillButtonDotIndicator dotView in DotViews)
			{
				dotView.SetIconResource(null);
			}
			return;
		}
		LoadHandleId = ResourceSystem.Instance.LoadAsync<UTexture>(IconPath, (Action<UTexture, string>)((UTexture? textureData, string _) =>
		{
			if (!IsEnable || IconPath != iconPath)
			{
				return;
			}
			foreach (SkillButtonDotIndicator dotView2 in DotViews)
			{
				dotView2.SetIconResource(textureData);
			}
		}), 100, "js_undefined");
	}

	protected override void OnBeforeDestroy()
	{
		IsEnable = false;
		DotViews.Clear();
		if (LoadHandleId != 0)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadHandleId);
			LoadHandleId = 0;
		}
	}
}
