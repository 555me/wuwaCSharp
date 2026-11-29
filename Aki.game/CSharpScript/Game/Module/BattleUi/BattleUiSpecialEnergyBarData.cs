using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.Fight.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiSpecialEnergyBarData
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreload_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleUiSpecialEnergyBarData _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleUiSpecialEnergyBarData battleUiSpecialEnergyBarData = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					BattleUiSpecialEnergyBarData battleUiSpecialEnergyBarData2 = _003C_003E4__this;
					battleUiSpecialEnergyBarData.IsLoading = true;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					string stringConfig = ConfigCommonParamById.GetStringConfig("SpecialEnergyBarInfoPath");
					ResourceSystem.Instance.LoadAsync<UDataTable>(stringConfig, (Action<UDataTable, string>)((UDataTable? table, string _) =>
					{
						if (battleUiSpecialEnergyBarData2.IsLoading)
						{
							battleUiSpecialEnergyBarData2.DataTable = table;
							if (table != null)
							{
								battleUiSpecialEnergyBarData2.IsInit = true;
								promise.SetResult(true);
							}
						}
					}), 100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreload_003Ed__8>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	public bool IsOpenLog;

	public bool IsSpecialEnergyBarEditorModeOpen;

	private UDataTable? DataTable;

	public List<int> EnvironmentPropertyList = new List<int>();

	public Dictionary<int, SpecialEnergyBarInfo> SpecialEnergyBarInfoMap = new Dictionary<int, SpecialEnergyBarInfo>();

	private bool IsInit;

	private bool IsLoading;

	public void Init()
	{
	}

	[AsyncStateMachine(typeof(_003CPreload_003Ed__8))]
	public UniTask<bool> Preload()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreload_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreload_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnLeaveLevel()
	{
		IsInit = false;
		IsLoading = false;
		DataTable = null;
		EnvironmentPropertyList.Clear();
		SpecialEnergyBarInfoMap.Clear();
	}

	public void Clear()
	{
	}

	public SpecialEnergyBarInfo? GetSpecialEnergyBarInfo(int id)
	{
		if (!IsInit)
		{
			return null;
		}
		if (!SpecialEnergyBarInfoMap.TryGetValue(id, out SpecialEnergyBarInfo value))
		{
			SSpecialEnergyBar dataTableRow = DataTableUtil.GetDataTableRow<SSpecialEnergyBar>(DataTable, id.ToString());
			value = new SpecialEnergyBarInfo();
			value.Init(id, dataTableRow);
			if (!GlobalData.IsPlayInEditor)
			{
				SpecialEnergyBarInfoMap[id] = value;
			}
		}
		return value;
	}
}
