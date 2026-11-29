using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;

internal class NormalRewardItem : GridProxyAbstract<int>
{
	private class EMoonSignInNormalRewardItemDefine
	{
		public const int MoonTexture = 0;

		public const int SimpleTexture = 1;

		public const int RewardItem1 = 2;

		public const int RewardItem2 = 3;

		public const int RewardItem3 = 4;

		public const int MaskItem = 5;

		public const int DisableTexture = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NormalRewardItem _003C_003E4__this;

		private RewardItem _003CnewRewardItem1_003E5__2;

		private RewardItem _003CnewRewardItem2_003E5__3;

		private RewardItem _003CnewRewardItem3_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NormalRewardItem normalRewardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					_003CnewRewardItem1_003E5__2 = new RewardItem();
					list.Add(_003CnewRewardItem1_003E5__2.CreateThenShowByActorAsync(((UActorComponent)normalRewardItem.GetItem(2)).GetOwner()));
					_003CnewRewardItem2_003E5__3 = new RewardItem();
					list.Add(_003CnewRewardItem2_003E5__3.CreateThenShowByActorAsync(((UActorComponent)normalRewardItem.GetItem(3)).GetOwner()));
					_003CnewRewardItem3_003E5__4 = new RewardItem();
					list.Add(_003CnewRewardItem3_003E5__4.CreateThenShowByActorAsync(((UActorComponent)normalRewardItem.GetItem(4)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				normalRewardItem.RewardItemList.Add(_003CnewRewardItem1_003E5__2);
				normalRewardItem.RewardItemList.Add(_003CnewRewardItem2_003E5__3);
				normalRewardItem.RewardItemList.Add(_003CnewRewardItem3_003E5__4);
				normalRewardItem.LevelSequencePlayer = new LevelSequencePlayer(normalRewardItem.RootItem);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CnewRewardItem1_003E5__2 = null;
				_003CnewRewardItem2_003E5__3 = null;
				_003CnewRewardItem3_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CnewRewardItem1_003E5__2 = null;
			_003CnewRewardItem2_003E5__3 = null;
			_003CnewRewardItem3_003E5__4 = null;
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

	private readonly List<RewardItem> RewardItemList = new List<RewardItem>();

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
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

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		Nullable phaseOfMoonById = MoonSignInConfig.Instance.GetPhaseOfMoonById(data);
		if (!phaseOfMoonById.HasValue)
		{
			return;
		}
		GetItem(5).SetUIActive(gridIndex % 2 == 1);
		PhaseOfMoon value = phaseOfMoonById.Value;
		SetTextureByPath(value.Texture, GetTexture(0));
		value = phaseOfMoonById.Value;
		SetTextureByPath(value.RewardTexture, GetTexture(1));
		value = phaseOfMoonById.Value;
		SetTextureByPath(value.Texture, GetTexture(6));
		RewardConfig instance = RewardConfig.Instance;
		value = phaseOfMoonById.Value;
		List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.Reward);
		MoonSignInData data2 = MoonSignInController.Instance.GetData();
		if (data2 == null)
		{
			return;
		}
		bool flag = !data2.CheckPhaseLock(data);
		UUITexture? texture = GetTexture(6);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!flag);
		}
		List<IRewardItemData> list = new List<IRewardItemData>();
		foreach (TItem item2 in dropPackagePreviewItemList)
		{
			RewardItemDataImpl item = new RewardItemDataImpl
			{
				ItemData = item2,
				HaveFinish = flag
			};
			list.Add(item);
		}
		for (int i = 0; i < RewardItemList.Count; i++)
		{
			RewardItem rewardItem = RewardItemList[i];
			if (i < list.Count)
			{
				IRewardItemData data3 = list[i];
				rewardItem.Refresh(data3, isSelected: false, 0);
			}
		}
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
	}
}
