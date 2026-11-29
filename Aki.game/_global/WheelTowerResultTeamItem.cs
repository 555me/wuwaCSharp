using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerResultTeamItem : GridProxyAbstract<NewTowerTeamRecordPb>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int gridIndex;

		public WheelTowerResultTeamItem _003C_003E4__this;

		public NewTowerTeamRecordPb data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerResultTeamItem wheelTowerResultTeamItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int num2 = gridIndex + 1;
					UUIText? text = wheelTowerResultTeamItem.GetText(0);
					if (text != null)
					{
						text.SetText((num2 >= 10) ? $"{num2}" : $"0{num2}", true);
					}
					if (wheelTowerResultTeamItem._roleLayout == null)
					{
						goto IL_0100;
					}
					UniTask val = wheelTowerResultTeamItem._roleLayout.RefreshByDataAsync(NoLinq.ToArray<int>((IEnumerable<int>)data.Roles));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__3>(ref val2, ref this);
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
				goto IL_0100;
				IL_0100:
				int num3 = ((data.Buffs.Count > 0) ? data.Buffs[0] : 0);
				UUIItem? item = wheelTowerResultTeamItem.GetItem(3);
				if (item != null)
				{
					item.SetUIActive(num3 <= 0);
				}
				UUIItem? item2 = wheelTowerResultTeamItem.GetItem(4);
				if (item2 != null)
				{
					item2.SetUIActive(num3 > 0);
				}
				if (num3 > 0)
				{
					Nullable buffConfigById = WheelTowerConfig.Instance.GetBuffConfigById(num3);
					if (buffConfigById.HasValue)
					{
						NewTowerBuff value = buffConfigById.Value;
						wheelTowerResultTeamItem.SetTextureByPath(value.Icon, wheelTowerResultTeamItem.GetTexture(5));
					}
					bool flag = WheelTowerModel.Instance.IsSpecialBuff(num3);
					UUISprite? sprite = wheelTowerResultTeamItem.GetSprite(7);
					if (sprite != null)
					{
						((UUIItem)sprite).SetUIActive(!flag);
					}
					UUISprite? sprite2 = wheelTowerResultTeamItem.GetSprite(8);
					if (sprite2 != null)
					{
						((UUIItem)sprite2).SetUIActive(flag);
					}
					UUITexture texture = wheelTowerResultTeamItem.GetTexture(5);
					if (texture != null)
					{
						bool flag2 = flag;
						Nullable val3 = ((UUIItem)texture).changeColor;
						((UUIItem)texture).SetChangeColor(flag2, ref val3);
					}
				}
				UUIText? text2 = wheelTowerResultTeamItem.GetText(6);
				if (text2 != null)
				{
					text2.SetText($"{data.Score}", true);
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

	private GenericLayout<WheelTowerResultRoleItem, int>? _roleLayout;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		_roleLayout = new GenericLayout<WheelTowerResultRoleItem, int>((UUILayoutBase)(object)GetHorizontalLayout(1), () => new WheelTowerResultRoleItem());
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__3))]
	public override UniTask RefreshAsync(NewTowerTeamRecordPb data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.gridIndex = gridIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
