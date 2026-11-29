using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarBase : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitByActorAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarBase _003C_003E4__this;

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
			SpecialEnergyBarBase specialEnergyBarBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarBase.CreateByActorAsync(actor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitByActorAsync_003Ed__22>(ref val2, ref this);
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
				specialEnergyBarBase.AddEvents();
				specialEnergyBarBase.RefreshVisible();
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
	private struct _003CInitByPathAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarBase _003C_003E4__this;

		public string prefabPath;

		public UUIItem parentItem;

		private Awaiter<AActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarBase specialEnergyBarBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<AActor> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0113;
					}
					specialEnergyBarBase.PrefabPath = prefabPath;
					val2 = BattleUiControl.Instance.Pool.LoadActorNoCache(prefabPath, parentItem).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CInitByPathAsync_003Ed__21>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val2.GetResult();
				if (!specialEnergyBarBase.Destroyed)
				{
					UniTask val3 = specialEnergyBarBase.CreateByActorAsync(result);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitByPathAsync_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_0113;
				}
				ActorSystem.Instance.Put("SpecialEnergyBar Has Destroyed", result, (TClearFunction)null);
				goto end_IL_000e;
				IL_0113:
				val.GetResult();
				specialEnergyBarBase.AddEvents();
				specialEnergyBarBase.RefreshVisible();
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
	private struct _003CInitKeyItem_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarBase _003C_003E4__this;

		public UUIItem keyItemContainer;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarBase specialEnergyBarBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cb;
				}
				if (specialEnergyBarBase.NeedInitKeyItem && !Info.Instance.IsInTouch() && specialEnergyBarBase.Config.KeyInfoList.Count > 0)
				{
					specialEnergyBarBase.KeyItem = new SpecialEnergyBarKeyItem();
					specialEnergyBarBase.KeyItem.SetConfig(specialEnergyBarBase.Config);
					UniTask val2 = specialEnergyBarBase.KeyItem.CreateThenShowByResourceIdAsync("UiItem_EnergyBarHotKey", keyItemContainer);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitKeyItem_003Ed__47>(ref val, ref this);
						return;
					}
					goto IL_00cb;
				}
				goto end_IL_000e;
				IL_00cb:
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
	private struct _003CInitNumItem_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarBase _003C_003E4__this;

		public UUIItem keyItemContainer;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarBase specialEnergyBarBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				if (specialEnergyBarBase.NeedInitNumItem)
				{
					specialEnergyBarBase.NumItem = new SpecialEnergyBarNumItem();
					UniTask val2 = specialEnergyBarBase.NumItem.CreateThenShowByResourceIdAsync("UiItem_EnergyBarTxtNum", keyItemContainer);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitNumItem_003Ed__48>(ref val, ref this);
						return;
					}
					goto IL_008e;
				}
				goto end_IL_000e;
				IL_008e:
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
	private struct _003CLoadEffects_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarBase specialEnergyBarBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d6;
				}
				if (specialEnergyBarBase.Config != null)
				{
					List<UniTask> list = new List<UniTask>();
					int count = specialEnergyBarBase.Config.NiagaraPathList.Count;
					for (int i = 0; i < count; i++)
					{
						specialEnergyBarBase.NiagaraList.Add(null);
						string path = specialEnergyBarBase.Config.NiagaraPathList[i];
						list.Add(specialEnergyBarBase.LoadNiagara(path, i, specialEnergyBarBase.NiagaraList));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadEffects_003Ed__45>(ref val, ref this);
						return;
					}
					goto IL_00d6;
				}
				goto end_IL_000e;
				IL_00d6:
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
	private struct _003CLoadNiagara_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<UNiagaraSystem?> niagaraList;

		public int index;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected Obj, but got Unknown
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					List<UNiagaraSystem?> niagaraList = this.niagaraList;
					int index = this.index;
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(path, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagara, string _) =>
					{
						niagaraList[index] = niagara;
						promise.TrySetResult();
					}), 103, "js_undefined");
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadNiagara_003Ed__46>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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

	protected bool Destroyed;

	protected string PrefabPath = string.Empty;

	protected BattleUiRoleData? RoleData;

	protected SpecialEnergyBarInfo? Config;

	protected EAttributeType AttributeId;

	protected EAttributeType MaxAttributeId;

	protected BaseAttributeComponent? AttributeComponent;

	protected BaseTagComponent? TagComponent;

	protected CharacterBuffComponent? BuffComponent;

	protected readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	protected bool HasKeyEnableTag;

	protected readonly List<UNiagaraSystem?> NiagaraList = new List<UNiagaraSystem>();

	protected bool NeedInitKeyItem = true;

	protected SpecialEnergyBarKeyItem? KeyItem;

	protected readonly List<SpecialEnergyBarKeyItem> ExtraKeyItemList = new List<SpecialEnergyBarKeyItem>();

	protected bool NeedInitNumItem;

	protected SpecialEnergyBarNumItem? NumItem;

	protected readonly SpecialEnergyBarPercentMachine PercentMachine = new SpecialEnergyBarPercentMachine();

	protected BattleUiTweenAnimPlayer? TweenAnimPlayer;

	private readonly Dictionary<EAttributeType, Action<EAttributeType, float, float>> AttributeChangedCallbackMap = new Dictionary<EAttributeType, Action<EAttributeType, float, float>>();

	protected int VisibleState;

	[AsyncStateMachine(typeof(_003CInitByPathAsync_003Ed__21))]
	public virtual UniTask InitByPathAsync(UUIItem parentItem, string prefabPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitByPathAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.prefabPath = prefabPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitByPathAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitByActorAsync_003Ed__22))]
	public UniTask InitByActorAsync(AActor actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitByActorAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitByActorAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void InitData(BattleUiRoleData? roleData, SpecialEnergyBarInfo config, bool needInitKeyItem = true)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		NeedInitKeyItem = needInitKeyItem;
		if (!Destroyed && roleData != null)
		{
			if (RoleData != null)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "能量条设置了多次角色的数据", default(ReadOnlySpan<(string, object)>));
				ClearAllAttributeChangedCallback();
				ClearAllTagCountChangedCallback();
			}
			RoleData = roleData;
			Config = config;
			AttributeId = (EAttributeType)config.AttributeId;
			MaxAttributeId = (EAttributeType)config.MaxAttributeId;
			AttributeComponent = RoleData.AttributeComponent;
			TagComponent = RoleData.GameplayTagComponent;
			BuffComponent = RoleData.BuffComponent;
			OnInitData();
			PercentMachine.Init(GetTargetAttributePercent());
			InitKeyEnableTag();
		}
	}

	protected virtual void OnInitData()
	{
	}

	protected virtual void AddEvents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		ListenForAttributeChanged(AttributeId, AttributeChanged);
		ListenForAttributeChanged(MaxAttributeId, MaxAttributeChanged);
	}

	protected virtual void RemoveEvents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		RemoveListenAttributeChanged(AttributeId, AttributeChanged);
		RemoveListenAttributeChanged(MaxAttributeId, MaxAttributeChanged);
	}

	public void SetVisible(bool bVisible, int type = 0)
	{
		VisibleState = VisibleStateUtil.SetVisible(VisibleState, bVisible, type);
		RefreshVisible();
	}

	protected virtual void RefreshVisible()
	{
		if (InAsyncLoading() || IsRegister || IsCreateOrCreating)
		{
			return;
		}
		if (VisibleState == 0)
		{
			if (!IsShowOrShowing)
			{
				Show();
			}
		}
		else if (IsShowOrShowing)
		{
			Hide();
		}
	}

	protected override bool DestroyOverride()
	{
		Destroyed = true;
		return false;
	}

	protected override void OnBeforeDestroy()
	{
		if (!InAsyncLoading())
		{
			RemoveEvents();
		}
		ClearAllTweenAnim();
		ClearAllAttributeChangedCallback();
		ClearAllTagCountChangedCallback();
		if (NeedInitKeyItem)
		{
			NeedInitKeyItem = false;
			KeyItem?.Destroy();
			KeyItem = null;
		}
		foreach (SpecialEnergyBarKeyItem extraKeyItem in ExtraKeyItemList)
		{
			extraKeyItem.Destroy();
		}
		ExtraKeyItemList.Clear();
		if (NeedInitNumItem)
		{
			NeedInitNumItem = false;
			NumItem?.Destroy();
			NumItem = null;
		}
		RoleData = null;
		AttributeComponent = null;
		TagComponent = null;
		BuffComponent = null;
	}

	public int? GetEntityId()
	{
		return RoleData?.EntityHandle?.Id;
	}

	public virtual void Tick(float delta)
	{
		if (PercentMachine.Update(delta))
		{
			OnBarPercentChanged();
		}
	}

	private void AttributeChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		OnAttributeChanged();
	}

	private void MaxAttributeChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		OnMaxAttributeChanged();
	}

	protected virtual void OnAttributeChanged()
	{
		PercentMachine.SetTargetPercent(GetTargetAttributePercent());
		OnBarPercentChanged();
	}

	protected virtual void OnMaxAttributeChanged()
	{
		PercentMachine.SetTargetPercent(GetTargetAttributePercent());
		OnBarPercentChanged();
	}

	protected virtual void OnBarPercentChanged()
	{
	}

	protected void ListenForAttributeChanged(EAttributeType attributeId, Action<EAttributeType, float, float> onAttributeChanged)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)attributeId > 0)
		{
			BaseAttributeComponent baseAttributeComponent = RoleData?.AttributeComponent;
			if (baseAttributeComponent != null)
			{
				baseAttributeComponent.AddListener(attributeId, onAttributeChanged);
				AttributeChangedCallbackMap[attributeId] = onAttributeChanged;
			}
		}
	}

	protected void RemoveListenAttributeChanged(EAttributeType attributeId, Action<EAttributeType, float, float> onAttributeChanged)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)attributeId > 0)
		{
			BaseAttributeComponent attributeComponent = AttributeComponent;
			if (attributeComponent != null)
			{
				attributeComponent.RemoveListener(attributeId, onAttributeChanged);
				AttributeChangedCallbackMap.Remove(attributeId);
			}
		}
	}

	private void ClearAllAttributeChangedCallback()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent attributeComponent = AttributeComponent;
		if (attributeComponent == null)
		{
			return;
		}
		foreach (var (attrId, callback) in AttributeChangedCallbackMap)
		{
			attributeComponent.RemoveListener(attrId, callback);
		}
		AttributeChangedCallbackMap.Clear();
	}

	protected void ListenForTagCountChanged(int tagId, BaseTagComponent.TTagChangedCallback onTagCountChange)
	{
		ITagTask tagTask = TagComponent?.ListenForTagAnyCountChanged(tagId, onTagCountChange);
		if (tagTask != null)
		{
			TagTaskList.Add(tagTask);
		}
	}

	protected void ClearAllTagCountChangedCallback()
	{
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
	}

	protected void ListenForTagAddOrRemoveChanged(int tagId, BaseTagComponent.TTagSwitchedCallback onTagChange)
	{
		ITagTask tagTask = TagComponent?.ListenForTagAddOrRemove(tagId, onTagChange);
		if (tagTask != null)
		{
			TagTaskList.Add(tagTask);
		}
	}

	protected int GetBuffCountByBuffId(long buffId)
	{
		return BuffComponent.GetBuffTotalStackById(buffId);
	}

	[AsyncStateMachine(typeof(_003CLoadEffects_003Ed__45))]
	protected UniTask LoadEffects()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadEffects_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadEffects_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadNiagara_003Ed__46))]
	private UniTask LoadNiagara(string path, int index, List<UNiagaraSystem?> niagaraList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadNiagara_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.path = path;
		obj.index = index;
		obj.niagaraList = niagaraList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadNiagara_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitKeyItem_003Ed__47))]
	protected virtual UniTask InitKeyItem(UUIItem keyItemContainer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitKeyItem_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.keyItemContainer = keyItemContainer;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitKeyItem_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitNumItem_003Ed__48))]
	protected UniTask InitNumItem(UUIItem keyItemContainer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitNumItem_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.keyItemContainer = keyItemContainer;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitNumItem_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void InitKeyEnableTag()
	{
		int keyEnableTagId = Config.KeyEnableTagId;
		if (keyEnableTagId != 0)
		{
			HasKeyEnableTag = TagComponent?.HasTag(keyEnableTagId) ?? false;
			ListenForTagAddOrRemoveChanged(keyEnableTagId, OnKeyEnableTagChanged);
		}
	}

	protected float GetTargetAttributePercent()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (AttributeComponent == null)
		{
			return 0f;
		}
		if ((int)AttributeId == 0 || (int)MaxAttributeId == 0)
		{
			return 0f;
		}
		float currentValue = AttributeComponent.GetCurrentValue(AttributeId);
		float currentValue2 = AttributeComponent.GetCurrentValue(MaxAttributeId);
		float result = 0f;
		if (currentValue2 > 0f)
		{
			result = currentValue / currentValue2;
		}
		return result;
	}

	protected virtual bool GetKeyEnable()
	{
		if (PercentMachine.GetCurPercent() < Config.DisableKeyOnPercent)
		{
			return false;
		}
		if (Config.KeyEnableTagId != 0 && !HasKeyEnableTag)
		{
			return false;
		}
		return true;
	}

	protected void OnKeyEnableTagChanged(int tagId, bool tagExist)
	{
		HasKeyEnableTag = tagExist;
		OnKeyEnableChanged();
	}

	protected virtual void OnKeyEnableChanged()
	{
	}

	public virtual void OnChangeVisibleByTagChange(bool visible)
	{
	}

	public virtual void ReplaceFullEffect(UNiagaraSystem niagara)
	{
	}

	public virtual void RevertFullEffect()
	{
	}

	protected void InitTweenAnim(int componentType)
	{
		if (TweenAnimPlayer == null)
		{
			TweenAnimPlayer = new BattleUiTweenAnimPlayer();
		}
		TweenAnimPlayer.InitTweenAnim(componentType, GetItem(componentType));
	}

	protected void PlayTweenAnim(int componentType)
	{
		TweenAnimPlayer?.PlayTweenAnim(componentType);
	}

	protected void StopTweenAnim(int componentType)
	{
		TweenAnimPlayer?.StopTweenAnim(componentType);
	}

	protected virtual void ClearAllTweenAnim()
	{
		TweenAnimPlayer?.Clear();
	}

	protected void SetTweenTimeScale(int componentType, float timeScale)
	{
		TweenAnimPlayer?.SetTweenTimeScale(componentType, timeScale);
	}
}
