using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class StrengthItemBase : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public StrengthItemBase _003C_003E4__this;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			StrengthItemBase strengthItemBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = strengthItemBase.CreateByResourceIdAsync(strengthItemBase.GetResourceId(), parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAsync_003Ed__9>(ref val2, ref this);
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

	[StaticVariableRuleIgnore]
	private static readonly Stat ListenTagStat = Stat.Create("[StrengthItem]ListenTag", "", "");

	protected bool IsAfterStart;

	protected BattleUiRoleData? RoleData;

	protected Action<bool>? UiVisibleChanged;

	protected readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	protected readonly Dictionary<EAttributeType, Action<EAttributeType, float, float>> AttributeChangedCallbackMap = new Dictionary<EAttributeType, Action<EAttributeType, float, float>>();

	protected bool TargetActive;

	protected bool EnableByHighPriority = true;

	protected BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	public void Init(UUIItem parentItem, BattleUiRoleData? roleData, Action<bool> uiVisibleChanged)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		RoleData = roleData;
		UiVisibleChanged = uiVisibleChanged;
		TargetActive = false;
		UniTaskExtensions.ContinueWith(InitAsync(parentItem), (Action)(() =>
		{
		}));
	}

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__9))]
	protected virtual UniTask InitAsync(UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual string GetResourceId()
	{
		return "UiItem_Endurance";
	}

	protected override void OnStart()
	{
		IsAfterStart = true;
		OnAddEvents();
		OnAddEntityEvents();
		OnRefreshRoleData();
		if (!EnableByHighPriority)
		{
			SetEnableByHighPriority(b: false);
		}
	}

	protected override void OnBeforeShow()
	{
		UiVisibleChanged?.Invoke(obj: true);
	}

	protected override void OnAfterHide()
	{
		UiVisibleChanged?.Invoke(obj: false);
	}

	protected override void OnBeforeDestroy()
	{
		OnRemoveEvents();
		RefreshRoleData(null);
		IsAfterStart = false;
		base.OnBeforeDestroy();
	}

	public override void SetActive(bool visibility)
	{
		if (TargetActive != visibility)
		{
			TargetActive = visibility;
			base.SetActive(visibility);
		}
	}

	public void RefreshRoleData(BattleUiRoleData? roleData)
	{
		if (RoleData != roleData)
		{
			ClearTagTask();
			ClearAllAttributeChangedCallback();
			OnRemoveEntityEvents();
			RoleData = roleData;
			if (IsAfterStart)
			{
				OnAddEntityEvents();
				OnRefreshRoleData();
			}
		}
	}

	public virtual void Tick(float delta)
	{
	}

	public bool GetUiVisible()
	{
		if (!IsShowing)
		{
			return IsShow;
		}
		return true;
	}

	protected virtual void OnAddEvents()
	{
	}

	protected virtual void OnRemoveEvents()
	{
	}

	public void SetEnableByHighPriority(bool b, bool force = false)
	{
		if (EnableByHighPriority != b || force)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("", GetType().Name);
			buffer[1] = ("", b);
			instance.Info((ELogModule)170, (ELogAuthor)97, "体力条 SetEnableStrengthItem", (ReadOnlySpan<(string, object)>)buffer);
			EnableByHighPriority = b;
			if (IsAfterStart)
			{
				OnEnableByHighPriority(b);
			}
		}
	}

	protected virtual void OnEnableByHighPriority(bool b)
	{
	}

	protected virtual void OnAddEntityEvents()
	{
	}

	protected virtual void OnRemoveEntityEvents()
	{
	}

	protected virtual void OnRefreshRoleData()
	{
	}

	protected void ListenForTagAddOrRemove(BaseTagComponent tagComponent, int? tagId, Action<int, bool> callback)
	{
		ITagTask tagTask = tagComponent.ListenForTagAddOrRemove(tagId, callback.Invoke, ListenTagStat);
		if (tagTask != null)
		{
			TagTaskList.Add(tagTask);
		}
	}

	protected void ClearTagTask()
	{
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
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
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)attributeId > 0)
		{
			BaseAttributeComponent baseAttributeComponent = RoleData?.AttributeComponent;
			if (baseAttributeComponent != null)
			{
				baseAttributeComponent.RemoveListener(attributeId, onAttributeChanged);
				AttributeChangedCallbackMap.Remove(attributeId);
			}
		}
	}

	private void ClearAllAttributeChangedCallback()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent baseAttributeComponent = RoleData?.AttributeComponent;
		if (baseAttributeComponent == null)
		{
			return;
		}
		foreach (var (attrId, callback) in AttributeChangedCallbackMap)
		{
			baseAttributeComponent.RemoveListener(attrId, callback);
		}
		AttributeChangedCallbackMap.Clear();
	}

	protected void InitTweenAnim(int componentType)
	{
		TweenAnimPlayer.InitTweenAnim(componentType, GetItem(componentType));
	}

	protected void PlayTweenAnim(int componentType)
	{
		TweenAnimPlayer.PlayTweenAnim(componentType);
	}

	protected void StopTweenAnim(int componentType)
	{
		TweenAnimPlayer.StopTweenAnim(componentType);
	}
}
