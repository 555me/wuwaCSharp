using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleBreachSuccessView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public enum ERoleBreachSuccessViewDefine
	{
		StarHorizontalLayout,
		MaskBtn,
		CurLevelText,
		MaxLevelText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleBreachSuccessView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleBreachSuccessView roleBreachSuccessView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0134;
				}
				if (roleBreachSuccessView.OpenParam is RoleBreachSuccessViewData roleBreachSuccessViewData)
				{
					roleBreachSuccessView.RoleId = roleBreachSuccessViewData.RoleDataId;
					roleBreachSuccessView.OnMaskClick = roleBreachSuccessViewData.OnMaskClick;
					RoleLevelData levelData = RoleModel.Instance.GetRoleInstanceById(roleBreachSuccessView.RoleId).GetLevelData();
					int breachLevel = levelData.GetBreachLevel();
					int maxBreachLevel = levelData.GetMaxBreachLevel();
					int level = levelData.GetLevel();
					int currentMaxLevel = levelData.GetCurrentMaxLevel();
					roleBreachSuccessView.GetText(2).SetText(level.ToString(), true);
					roleBreachSuccessView.GetText(3).SetText(currentMaxLevel.ToString(), true);
					roleBreachSuccessView.StarLayout = new GenericLayout<CSharpScript.Game.Module.RoleUi.StarItem, IStarItemData>((UUILayoutBase)(object)roleBreachSuccessView.GetHorizontalLayout(0), roleBreachSuccessView.InitStarItem);
					UniTask val2 = roleBreachSuccessView.UpdateStar(breachLevel, maxBreachLevel);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0134;
				}
				Log.Instance.Error((ELogModule)63, (ELogAuthor)79, "RoleBreachSuccessView OpenParam is not valid", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0134:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CUpdateStar_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int breachLevel;

		public int maxLevel;

		public RoleBreachSuccessView _003C_003E4__this;

		private int _003CsuccessStarIndex_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleBreachSuccessView roleBreachSuccessView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0102;
				}
				_003CsuccessStarIndex_003E5__2 = breachLevel - 1;
				if (_003CsuccessStarIndex_003E5__2 >= 0)
				{
					List<IStarItemData> list = new List<IStarItemData>(maxLevel);
					for (int i = 0; i < maxLevel; i++)
					{
						StarItemData item = new StarItemData
						{
							StarOnActive = (i < _003CsuccessStarIndex_003E5__2),
							StarOffActive = (i >= _003CsuccessStarIndex_003E5__2),
							StarNextActive = false,
							StarLoopActive = false,
							PlayLoopSequence = false,
							PlayActivateSequence = false
						};
						list.Add(item);
					}
					UniTask val2 = roleBreachSuccessView.StarLayout.RefreshByDataAsync(list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateStar_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0102;
				}
				goto end_IL_000e;
				IL_0102:
				val.GetResult();
				roleBreachSuccessView.SuccessStarItem = roleBreachSuccessView.StarLayout.GetLayoutItemByIndex(_003CsuccessStarIndex_003E5__2);
				end_IL_000e:;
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

	private int RoleId;

	private Action? OnMaskClick;

	protected CSharpScript.Game.Module.RoleUi.StarItem? SuccessStarItem;

	protected GenericLayout<CSharpScript.Game.Module.RoleUi.StarItem, IStarItemData>? StarLayout;

	protected List<CSharpScript.Game.Module.RoleUi.StarItem> StarList = new List<CSharpScript.Game.Module.RoleUi.StarItem>();

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnMaskClickInternal));
		BtnBindInfo = list2;
	}

	protected void OnMaskClickInternal()
	{
		OnMaskClick?.Invoke();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterPlayStartSequence()
	{
		SuccessStarItem?.PlayActiveSequence();
	}

	private CSharpScript.Game.Module.RoleUi.StarItem InitStarItem()
	{
		return new CSharpScript.Game.Module.RoleUi.StarItem();
	}

	[AsyncStateMachine(typeof(_003CUpdateStar_003Ed__12))]
	protected UniTask UpdateStar(int breachLevel, int maxLevel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateStar_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.breachLevel = breachLevel;
		obj.maxLevel = maxLevel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateStar_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
