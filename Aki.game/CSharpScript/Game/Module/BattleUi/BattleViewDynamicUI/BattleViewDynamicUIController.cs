using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.BattleViewDynamicUI;

[Controller(0)]
public class BattleViewDynamicUIController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateDynamicUIAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleViewDynamicUiBase panel;

		public string resourceId;

		public UUIItem parentItem;

		public BattleViewDynamicUIController _003C_003E4__this;

		public EBattleViewDynamicUIType uiType;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleViewDynamicUIController battleViewDynamicUIController = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = panel.CreateThenShowByResourceIdAsync(resourceId, parentItem);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDynamicUIAsync_003Ed__18>(ref val2, ref this);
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
					battleViewDynamicUIController.OnUILoadCompleted(uiType, panel);
				}
				catch (Exception ex)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("uiType", uiType.ToString());
					buffer[1] = ("resourceId", resourceId);
					buffer[2] = ("error", ex.Message);
					instance.ErrorWithStack((ELogModule)35, (ELogAuthor)18, "[BattleViewDynamicUI] 资源加载失败", ex, (ReadOnlySpan<(string, object)>)buffer);
					battleViewDynamicUIController.TickDynamicUITypeSet.Remove(uiType);
					battleViewDynamicUIController.DynamicUIMap.Remove(uiType);
				}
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

	private BattleView? CurrentBattleView;

	private readonly Dictionary<EBattleViewDynamicUIType, DynamicUIRecord> DynamicUIMap = new Dictionary<EBattleViewDynamicUIType, DynamicUIRecord>();

	private readonly HashSet<EBattleViewDynamicUIType> TickDynamicUITypeSet = new HashSet<EBattleViewDynamicUIType>();

	private readonly List<BattleViewDynamicUiBase> TickingDynamicUIList = new List<BattleViewDynamicUiBase>();

	private bool IsClearing;

	private readonly List<EBattleViewDynamicUIType> PendingUITypes = new List<EBattleViewDynamicUIType>();

	private static BattleViewDynamicUIController? _Instance;

	public static BattleViewDynamicUIController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		PendingUITypes.Clear();
		ClearAllDynamicUI();
		CurrentBattleView = null;
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		PendingUITypes.Clear();
		ClearAllDynamicUI();
		CurrentBattleView = null;
		return true;
	}

	public void RegisterBattleView(BattleView battleView)
	{
		CurrentBattleView = battleView;
		FlushPendingUITypes();
	}

	public void UnregisterBattleView(BattleView battleView)
	{
		if (CurrentBattleView == battleView)
		{
			PendingUITypes.Clear();
			ClearAllDynamicUI();
			CurrentBattleView = null;
		}
	}

	public void TryCreateDynamicUI(EBattleViewDynamicUIType uiType)
	{
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		if (!BattleViewDynamicUIDefine.BattleViewDynamicUIConfigMap.TryGetValue(uiType, out BattleViewDynamicUIConfig value))
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)18, "[BattleViewDynamicUI] 未找到对应配置，请在 BattleViewDynamicUIDefine 中注册", new ReadOnlySpan<(string, object)>(("uiType", (object)uiType.ToString())));
			return;
		}
		if (string.IsNullOrEmpty(value.ResourceId))
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)18, "[BattleViewDynamicUI] resourceId 为空", new ReadOnlySpan<(string, object)>(("uiType", (object)uiType.ToString())));
			return;
		}
		BattleView currentBattleView = CurrentBattleView;
		if (currentBattleView == null || currentBattleView.IsDestroyOrDestroying)
		{
			if (!PendingUITypes.Contains(uiType))
			{
				PendingUITypes.Add(uiType);
			}
			return;
		}
		if (DynamicUIMap.ContainsKey(uiType))
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)18, "[BattleViewDynamicUI] 该 uiType 已存在或正在加载中，忽略重复创建请求", new ReadOnlySpan<(string, object)>(("uiType", (object)uiType.ToString())));
			return;
		}
		UUIItem dynamicUIRootItem = currentBattleView.GetDynamicUIRootItem(value.ChildType);
		if (dynamicUIRootItem == null || !((UnrealObject)dynamicUIRootItem).IsValid())
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)18, "[BattleViewDynamicUI] GetDynamicUIRootItem 返回无效节点，请检查配置", new ReadOnlySpan<(string, object)>(("uiType", (object)uiType.ToString())));
			return;
		}
		DynamicUIMap[uiType] = new DynamicUIRecord
		{
			IsLoading = true
		};
		BattleViewDynamicUiBase panel = value.CreateUi();
		UniTaskExtensions.Forget(CreateDynamicUIAsync(uiType, value.ResourceId, dynamicUIRootItem, panel));
	}

	public bool IsDynamicUiShow(EBattleViewDynamicUIType uiType)
	{
		return DynamicUIMap.ContainsKey(uiType);
	}

	public void TickDynamicUI(BattleView battleView, float delta)
	{
		if (CurrentBattleView != battleView || TickDynamicUITypeSet.Count == 0)
		{
			return;
		}
		TickingDynamicUIList.Clear();
		foreach (EBattleViewDynamicUIType item in TickDynamicUITypeSet)
		{
			if (DynamicUIMap.TryGetValue(item, out DynamicUIRecord value) && !value.IsLoading && value.Instance != null)
			{
				TickingDynamicUIList.Add(value.Instance);
			}
		}
		try
		{
			for (int i = 0; i < TickingDynamicUIList.Count; i++)
			{
				TickingDynamicUIList[i].Tick(delta);
			}
		}
		finally
		{
			TickingDynamicUIList.Clear();
		}
	}

	public void RegisterDynamicUITick(BattleViewDynamicUiBase dynamicUI)
	{
		if (dynamicUI.CanTick && BattleViewDynamicUIDefine.TryGetDynamicUIType(dynamicUI.GetType(), out var uiType))
		{
			TickDynamicUITypeSet.Add(uiType);
		}
	}

	public void UnregisterDynamicUITick(BattleViewDynamicUiBase dynamicUI)
	{
		if (BattleViewDynamicUIDefine.TryGetDynamicUIType(dynamicUI.GetType(), out var uiType))
		{
			TickDynamicUITypeSet.Remove(uiType);
		}
	}

	public void TryDestroyDynamicUI(EBattleViewDynamicUIType uiType)
	{
		bool flag = PendingUITypes.Remove(uiType);
		if (!DynamicUIMap.TryGetValue(uiType, out DynamicUIRecord value))
		{
			if (!flag)
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)18, "[BattleViewDynamicUI] TryDestroyDynamicUI：未找到对应实例，可能已销毁或从未创建", new ReadOnlySpan<(string, object)>(("uiType", (object)uiType.ToString())));
			}
		}
		else
		{
			TickDynamicUITypeSet.Remove(uiType);
			DynamicUIMap.Remove(uiType);
			DestroyUIFromRecord(value);
		}
	}

	public void ClearAllDynamicUI()
	{
		if (DynamicUIMap.Count == 0)
		{
			TickDynamicUITypeSet.Clear();
			TickingDynamicUIList.Clear();
			return;
		}
		IsClearing = true;
		foreach (DynamicUIRecord value in DynamicUIMap.Values)
		{
			DestroyUIFromRecord(value);
		}
		TickingDynamicUIList.Clear();
		TickDynamicUITypeSet.Clear();
		DynamicUIMap.Clear();
		IsClearing = false;
	}

	[AsyncStateMachine(typeof(_003CCreateDynamicUIAsync_003Ed__18))]
	private UniTask CreateDynamicUIAsync(EBattleViewDynamicUIType uiType, string resourceId, UUIItem parentItem, BattleViewDynamicUiBase panel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDynamicUIAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiType = uiType;
		obj.resourceId = resourceId;
		obj.parentItem = parentItem;
		obj.panel = panel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDynamicUIAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnUILoadCompleted(EBattleViewDynamicUIType uiType, BattleViewDynamicUiBase panel)
	{
		if (IsClearing)
		{
			if (!panel.IsDestroyOrDestroying)
			{
				panel.Destroy();
			}
		}
		else if (!DynamicUIMap.ContainsKey(uiType))
		{
			if (!panel.IsDestroyOrDestroying)
			{
				panel.Destroy();
			}
		}
		else if (panel.IsDestroyOrDestroying)
		{
			TickDynamicUITypeSet.Remove(uiType);
			DynamicUIMap.Remove(uiType);
		}
		else
		{
			DynamicUIMap[uiType] = new DynamicUIRecord
			{
				Instance = panel,
				IsLoading = false
			};
			RegisterDynamicUITick(panel);
		}
	}

	private void FlushPendingUITypes()
	{
		if (PendingUITypes.Count != 0)
		{
			EBattleViewDynamicUIType[] array = PendingUITypes.ToArray();
			PendingUITypes.Clear();
			EBattleViewDynamicUIType[] array2 = array;
			foreach (EBattleViewDynamicUIType uiType in array2)
			{
				TryCreateDynamicUI(uiType);
			}
		}
	}

	private static void DestroyUIFromRecord(DynamicUIRecord uiRecord)
	{
		if (!uiRecord.IsLoading && uiRecord.Instance != null)
		{
			BattleViewDynamicUiBase instance = uiRecord.Instance;
			if (!instance.IsDestroyOrDestroying)
			{
				instance.Destroy();
			}
		}
	}

	public static BattleViewDynamicUIController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new BattleViewDynamicUIController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleViewDynamicUIController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
