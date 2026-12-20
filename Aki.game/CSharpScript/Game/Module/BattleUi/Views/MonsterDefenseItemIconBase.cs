using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MonsterDefenseItemIconBase : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MonsterDefenseItemIconBase _003C_003E4__this;

		public AActor actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MonsterDefenseItemIconBase monsterDefenseItemIconBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = monsterDefenseItemIconBase.CreateByActorAsync(actor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__3>(ref val2, ref this);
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

	protected MonsterExplicitAttrData? AttrData;

	protected int PathIndex;

	protected int DepthIndex;

	protected BattleUiTweenAnimPlayer? TweenAnimPlayer;

	protected int ComponentTypeIconIn;

	protected int ComponentTypeIconOut;

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__3))]
	public UniTask InitializeAsync(AActor actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(MonsterExplicitAttrData attrData, int pathIndex, int depthIndex)
	{
		AttrData = attrData;
		PathIndex = pathIndex;
		DepthIndex = depthIndex;
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetHierarchyIndex(depthIndex);
		}
		OnRefresh();
		PlayIconInAnim();
	}

	protected virtual void OnRefresh()
	{
	}

	public void PreHide()
	{
		PlayIconOutAnim();
	}

	public void Clear()
	{
		AttrData = null;
		PathIndex = 0;
		DepthIndex = 0;
		OnClear();
	}

	protected virtual void OnClear()
	{
	}

	protected void InitIconAnim(int componentTypeIn, int componentTypeOut)
	{
		TweenAnimPlayer = new BattleUiTweenAnimPlayer();
		ComponentTypeIconIn = componentTypeIn;
		ComponentTypeIconOut = componentTypeOut;
		TweenAnimPlayer.InitTweenAnim(componentTypeIn, GetItem(componentTypeIn));
		TweenAnimPlayer.InitTweenAnim(componentTypeOut, GetItem(componentTypeOut));
	}

	protected void PlayIconInAnim()
	{
		if (TweenAnimPlayer != null)
		{
			TweenAnimPlayer.StopTweenAnim(ComponentTypeIconOut);
			TweenAnimPlayer.PlayTweenAnim(ComponentTypeIconIn);
		}
	}

	protected void PlayIconOutAnim()
	{
		if (TweenAnimPlayer != null)
		{
			TweenAnimPlayer.StopTweenAnim(ComponentTypeIconIn);
			TweenAnimPlayer.PlayTweenAnim(ComponentTypeIconOut);
		}
	}
}
