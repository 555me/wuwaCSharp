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

public class BuildingMapShowRoleModule : UiPanelBase
{
	private static class EComponents
	{
		public const int RoleItem1 = 0;

		public const int RoleItem2 = 1;

		public const int RoleItem3 = 2;

		public const int RoleItem4 = 3;

		public const int RoleItem5 = 4;

		public const int RoleItem6 = 5;

		public const int RoleItem7 = 6;

		public const int RoleItem8 = 7;

		public const int RoleItem9 = 8;

		public const int RoleItem10 = 9;

		public const int RoleItem11 = 10;

		public const int RoleItem12 = 11;

		public const int RoleItem13 = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BuildingMapShowRoleModule _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BuildingMapShowRoleModule buildingMapShowRoleModule = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					List<UUITexture> roleTextureList = buildingMapShowRoleModule.GetRoleTextureList();
					List<EditTeamData> helpEditTeamDataList = MoonChasingBusinessModel.Instance.GetHelpEditTeamDataList(withMainRole: true);
					List<UniTask> list = new List<UniTask>();
					List<EditTeamData>.Enumerator enumerator = helpEditTeamDataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							EditTeamData current = enumerator.Current;
							EntrustRole entrustRoleById = BusinessConfig.Instance.GetEntrustRoleById(current.Id);
							int mapSortId = entrustRoleById.MapSortId;
							UUITexture val = roleTextureList[mapSortId - 1];
							((UUIItem)val).SetUIActive(current.IsOwn);
							if (current.IsOwn)
							{
								UniTask item = buildingMapShowRoleModule.SetTextureAsync(entrustRoleById.Portrait, val);
								list.Add(item);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUITexture)),
			(6, typeof(UUITexture)),
			(7, typeof(UUITexture)),
			(8, typeof(UUITexture)),
			(9, typeof(UUITexture)),
			(10, typeof(UUITexture)),
			(11, typeof(UUITexture)),
			(12, typeof(UUITexture))
		};
	}

	protected List<UUITexture> GetRoleTextureList()
	{
		return new List<UUITexture>
		{
			GetTexture(0),
			GetTexture(1),
			GetTexture(2),
			GetTexture(3),
			GetTexture(4),
			GetTexture(5),
			GetTexture(6),
			GetTexture(7),
			GetTexture(8),
			GetTexture(9),
			GetTexture(10),
			GetTexture(11),
			GetTexture(12)
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
