using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRogueCardShopItem : GridProxyAbstract<GoodsDetail>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueCardShopItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardShopItem survivorsRogueCardShopItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					survivorsRogueCardShopItem.LevelSequencePlayer = new LevelSequencePlayer(survivorsRogueCardShopItem.RootItem);
					survivorsRogueCardShopItem.ArrowSequencePlayer = new LevelSequencePlayer(survivorsRogueCardShopItem.GetItem(8));
					survivorsRogueCardShopItem.CardItem = new SurvivorsRogueCardBase();
					list.Add(survivorsRogueCardShopItem.CardItem.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueCardShopItem.GetItem(0)).GetOwner()));
					survivorsRogueCardShopItem.LvNodeLayout = new GenericLayout<SurvivorsRogueLvNode, ISurvivorsLvNodeData>((UUILayoutBase)(object)survivorsRogueCardShopItem.GetVerticalLayout(3), survivorsRogueCardShopItem.CreateLvNode);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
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
				survivorsRogueCardShopItem.CardItem.BindLockFunction(survivorsRogueCardShopItem.OnClickLock);
				survivorsRogueCardShopItem.CardItem.BindOnStateChangeCallback(survivorsRogueCardShopItem.OnStateChange);
				survivorsRogueCardShopItem.CardItem.BindOnHoverCallback(survivorsRogueCardShopItem.OnHover);
				survivorsRogueCardShopItem.CardItem.BindOnUnHoverCallback(survivorsRogueCardShopItem.OnUnHover);
				survivorsRogueCardShopItem.GetItem(8).SetUIActive(false);
				survivorsRogueCardShopItem.RefreshPurchased(isPurchased: true);
				survivorsRogueCardShopItem.RootActor.OnSequencePlayEvent.Bind((Action<string, string>)survivorsRogueCardShopItem.OnEventSequence);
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
	private struct _003CPlayImportantNodeAnim_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueCardShopItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardShopItem survivorsRogueCardShopItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<int>.Enumerator enumerator = survivorsRogueCardShopItem.HighlightNodeLvList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							SurvivorsRogueLvNode layoutItemByKey = survivorsRogueCardShopItem.LvNodeLayout.GetLayoutItemByKey(current);
							if (layoutItemByKey != null && layoutItemByKey.Data.IsImportant)
							{
								list.Add(layoutItemByKey.PlayImportantNodeAnim());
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
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayImportantNodeAnim_003Ed__32>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueCardShopItem _003C_003E4__this;

		public GoodsDetail data;

		public int gridIndex;

		public bool isSelected;

		private bool _003CisPurchased_003E5__2;

		private List<ISurvivorsLvNodeData> _003CnodeDataList_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_052a: Unknown result type (might be due to invalid IL or missing references)
			//IL_052f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0537: Unknown result type (might be due to invalid IL or missing references)
			//IL_0622: Unknown result type (might be due to invalid IL or missing references)
			//IL_0627: Unknown result type (might be due to invalid IL or missing references)
			//IL_062f: Unknown result type (might be due to invalid IL or missing references)
			//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0371: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_0387: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_039d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0406: Unknown result type (might be due to invalid IL or missing references)
			//IL_040b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0421: Unknown result type (might be due to invalid IL or missing references)
			//IL_0426: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0690: Unknown result type (might be due to invalid IL or missing references)
			//IL_0695: Unknown result type (might be due to invalid IL or missing references)
			//IL_0699: Unknown result type (might be due to invalid IL or missing references)
			//IL_069e: Unknown result type (might be due to invalid IL or missing references)
			//IL_049e: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0607: Unknown result type (might be due to invalid IL or missing references)
			//IL_0609: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_046d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0472: Unknown result type (might be due to invalid IL or missing references)
			//IL_0481: Unknown result type (might be due to invalid IL or missing references)
			//IL_0486: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_050f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0511: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardShopItem survivorsRogueCardShopItem = _003C_003E4__this;
			try
			{
				SurvivorsGainData survivorsGainData;
				DicIntInt value3;
				UniTask val2;
				Awaiter val;
				SurvivorsRogueItemCard survivorsRogueItemCard;
				SurvivorsWeaponLv survivorsWeaponLv;
				Nullable survivorsWeapon;
				Nullable survivorsWeaponLv2;
				SurvivorsRogueWeaponCard survivorsRogueWeaponCard;
				SurvivorsWeaponLv value4;
				SurvivorsWeapon value5;
				SurvivorsRogueWeaponCard survivorsRogueWeaponCard2;
				List<int> list2;
				int num4;
				int maxLevel2;
				int level2;
				switch (num)
				{
				default:
				{
					survivorsRogueCardShopItem.Data = data;
					_003CisPurchased_003E5__2 = data.IsSell;
					survivorsGainData = data.SurvivorsGainData;
					_003CnodeDataList_003E5__3 = new List<ISurvivorsLvNodeData>();
					switch (((object)survivorsGainData.DataCase/*cast due to constrained. prefix*/).ToString())
					{
					case "Proto_SurvivorsRoleLv":
						break;
					case "Proto_SurvivorsWeaponLv":
						goto IL_031c;
					case "Proto_SurvivorsToken":
						goto IL_0552;
					default:
						goto IL_0645;
					}
					SurvivorsRoleLv survivorsRoleLv = survivorsGainData.SurvivorsRoleLv;
					Nullable survivorsRole = SurvivorsRogueConfig.Instance.GetSurvivorsRole(survivorsRoleLv.RoleId);
					Nullable survivorsRoleLv2 = SurvivorsRogueConfig.Instance.GetSurvivorsRoleLv(survivorsGainData.ConfigId);
					RoleModel instance = RoleModel.Instance;
					SurvivorsRole value = survivorsRole.Value;
					RoleDataBase roleDataById = instance.GetRoleDataById(value.TrialRoleId);
					SurvivorsRogueCharacterCard survivorsRogueCharacterCard = new SurvivorsRogueCharacterCard
					{
						Type = ESurvivorsRogueItemType.Character,
						Id = survivorsRoleLv.RoleId,
						Index = gridIndex
					};
					SurvivorsRoleLv value2 = survivorsRoleLv2.Value;
					survivorsRogueCharacterCard.QualityId = value2.Quality;
					survivorsRogueCharacterCard.TitleText = roleDataById.GetName();
					value2 = survivorsRoleLv2.Value;
					survivorsRogueCharacterCard.DescId = value2.Describe ?? "";
					survivorsRogueCharacterCard.UseToggle = true;
					survivorsRogueCharacterCard.IsLevelUp = !_003CisPurchased_003E5__2;
					survivorsRogueCharacterCard.NeedLock = !_003CisPurchased_003E5__2;
					survivorsRogueCharacterCard.LockState = data.IsLock;
					value2 = survivorsRoleLv2.Value;
					survivorsRogueCharacterCard.PropertyId = value2.PropertyId;
					int? lvUpCount;
					if (!_003CisPurchased_003E5__2)
					{
						value2 = survivorsRoleLv2.Value;
						lvUpCount = value2.Level;
					}
					else
					{
						lvUpCount = null;
					}
					survivorsRogueCharacterCard.LvUpCount = lvUpCount;
					survivorsRogueCharacterCard.Cost = (_003CisPurchased_003E5__2 ? ((int?)null) : new int?(data.CurPrice));
					survivorsRogueCharacterCard.TagVisible = false;
					SurvivorsRogueCharacterCard survivorsRogueCharacterCard2 = survivorsRogueCharacterCard;
					List<int> list = new List<int>();
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						value = survivorsRole.Value;
						if (num3 >= value.EvolveIdsLength)
						{
							break;
						}
						value = survivorsRole.Value;
						value3 = value.EvolveIds(num2).Value;
						list.Add(value3.Value);
						num2++;
					}
					int maxLevel = survivorsRoleLv.SurvivorsRole.MaxLevel;
					int level = survivorsRoleLv.SurvivorsRole.Level;
					value2 = survivorsRoleLv2.Value;
					_003CnodeDataList_003E5__3 = survivorsRogueCardShopItem.GetLvNodeDataList(maxLevel, list, level, value2.Level);
					val2 = survivorsRogueCardShopItem.CardItem.Apply(survivorsRogueCharacterCard2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0310;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0310;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0546;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_063e;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_06e7;
					}
					IL_0552:
					survivorsRogueItemCard = SurvivorsRogueCardDataFactory.CreateGeneralItem(survivorsGainData.ConfigId);
					survivorsRogueItemCard.Index = gridIndex;
					survivorsRogueItemCard.UseToggle = true;
					survivorsRogueItemCard.NeedLock = !_003CisPurchased_003E5__2;
					survivorsRogueItemCard.LockState = data.IsLock;
					survivorsRogueItemCard.Cost = data.CurPrice;
					survivorsRogueItemCard.TagVisible = !_003CisPurchased_003E5__2;
					survivorsRogueCardShopItem.HighlightNodeLvList.Clear();
					val2 = survivorsRogueCardShopItem.CardItem.Apply(survivorsRogueItemCard);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_063e;
					IL_06e7:
					val.GetResult();
					break;
					IL_063e:
					val.GetResult();
					goto IL_0645;
					IL_031c:
					survivorsWeaponLv = survivorsGainData.SurvivorsWeaponLv;
					survivorsWeapon = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(survivorsWeaponLv.WeaponId);
					survivorsWeaponLv2 = SurvivorsRogueConfig.Instance.GetSurvivorsWeaponLv(survivorsGainData.ConfigId);
					survivorsRogueWeaponCard = new SurvivorsRogueWeaponCard
					{
						Type = ESurvivorsRogueItemType.Weapon,
						Id = survivorsWeaponLv.WeaponId,
						Index = gridIndex
					};
					value4 = survivorsWeaponLv2.Value;
					survivorsRogueWeaponCard.QualityId = value4.Quality;
					value5 = survivorsWeapon.Value;
					survivorsRogueWeaponCard.TitleId = value5.Name;
					value4 = survivorsWeaponLv2.Value;
					survivorsRogueWeaponCard.DescId = value4.Describe ?? "";
					survivorsRogueWeaponCard.UseToggle = true;
					survivorsRogueWeaponCard.IsLevelUp = !_003CisPurchased_003E5__2;
					survivorsRogueWeaponCard.NeedLock = !_003CisPurchased_003E5__2;
					survivorsRogueWeaponCard.LockState = data.IsLock;
					value4 = survivorsWeaponLv2.Value;
					survivorsRogueWeaponCard.PropertyId = value4.PropertyId;
					value4 = survivorsWeaponLv2.Value;
					survivorsRogueWeaponCard.LvUpCount = value4.Level;
					survivorsRogueWeaponCard.Cost = data.CurPrice;
					survivorsRogueWeaponCard.TagVisible = false;
					survivorsRogueWeaponCard2 = survivorsRogueWeaponCard;
					list2 = new List<int>();
					num4 = 0;
					while (true)
					{
						int num5 = num4;
						value5 = survivorsWeapon.Value;
						if (num5 >= value5.EvolveIdsLength)
						{
							break;
						}
						value5 = survivorsWeapon.Value;
						value3 = value5.EvolveIds(num4).Value;
						list2.Add(value3.Value);
						num4++;
					}
					maxLevel2 = survivorsWeaponLv.SurvivorsWeapon.MaxLevel;
					level2 = survivorsWeaponLv.SurvivorsWeapon.Level;
					value4 = survivorsWeaponLv2.Value;
					_003CnodeDataList_003E5__3 = survivorsRogueCardShopItem.GetLvNodeDataList(maxLevel2, list2, level2, value4.Level);
					val2 = survivorsRogueCardShopItem.CardItem.Apply(survivorsRogueWeaponCard2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0546;
					IL_0546:
					val.GetResult();
					goto IL_0645;
					IL_0645:
					if (_003CisPurchased_003E5__2)
					{
						break;
					}
					survivorsRogueCardShopItem.GetItem(5).SetUIActive(false);
					survivorsRogueCardShopItem.NeedLvInfo = _003CnodeDataList_003E5__3.Count > 0;
					if (!survivorsRogueCardShopItem.NeedLvInfo)
					{
						break;
					}
					val2 = survivorsRogueCardShopItem.LvNodeLayout.RefreshByDataAsync(_003CnodeDataList_003E5__3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_06e7;
					IL_0310:
					val.GetResult();
					goto IL_0645;
				}
				survivorsRogueCardShopItem.RefreshSelected(isSelected);
				survivorsRogueCardShopItem.RefreshPrice();
				survivorsRogueCardShopItem.RefreshPurchased(_003CisPurchased_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CnodeDataList_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CnodeDataList_003E5__3 = null;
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

	private const string SEQ_LIGHT = "Start";

	private const string SEQ_CLOSE = "Close";

	private LevelSequencePlayer? LevelSequencePlayer;

	private LevelSequencePlayer? ArrowSequencePlayer;

	public SurvivorsRogueCardBase? CardItem;

	private GoodsDetail Data;

	private bool NeedLvInfo;

	private GenericLayout<SurvivorsRogueLvNode, ISurvivorsLvNodeData>? LvNodeLayout;

	private readonly List<int> HighlightNodeLvList = new List<int>();

	public Action<GoodsDetail>? OnPurchaseBtnClickCallback;

	public Action<GoodsDetail, bool>? OnClickLockCallback;

	public Action<GoodsDetail, bool>? OnStateChangeCallback;

	private bool AnimState;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickBtnPurchase)) };
	}

	private void OnClickBtnPurchase()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (HasImportantNode())
		{
			SetAnimOn(bOn: true);
			UniTaskExtensions.ContinueWith(PlayImportantNodeAnim(), (Action)(() =>
			{
				OnPurchaseBtnClickCallback?.Invoke(Data);
			}));
		}
		else
		{
			OnPurchaseBtnClickCallback?.Invoke(Data);
		}
	}

	private void OnClickLock(ISurvivorsRogueCardBase data, bool bLock)
	{
		OnClickLockCallback?.Invoke(Data, bLock);
	}

	private void OnStateChange(ISurvivorsRogueCardBase data, EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		OnStateChangeCallback?.Invoke(Data, (int)state == 1);
	}

	private void OnHover(ISurvivorsRogueCardBase data, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state != 1)
		{
			RefreshSelected(bSelected: true, preSelect: true);
		}
	}

	private void OnUnHover(ISurvivorsRogueCardBase data, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state != 1)
		{
			RefreshSelected(bSelected: false, preSelect: true);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		SurvivorsRogueModel.Instance.BattleData.BehaviorDelegate.AddTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)0), RefreshPrice);
	}

	protected override void OnBeforeDestroy()
	{
		SurvivorsRogueModel.Instance.BattleData.BehaviorDelegate.RemoveTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)0), RefreshPrice);
		((FScriptDelegate)RootActor.OnSequencePlayEvent).Unbind();
	}

	private SurvivorsRogueLvNode CreateLvNode()
	{
		return new SurvivorsRogueLvNode();
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__23))]
	public override UniTask RefreshAsync(GoodsDetail data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.isSelected = isSelected;
		obj.gridIndex = gridIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		if (sequenceName == "None" && eventName == "PlayStart" && Data != null && !Data.IsLock)
		{
			LevelSequencePlayer?.PlayOrReplaySequenceByName("Start");
		}
	}

	private List<ISurvivorsLvNodeData> GetLvNodeDataList(int maxLevel, List<int> importantNodeLevel, int curLevel, int upLevel)
	{
		HighlightNodeLvList.Clear();
		if (curLevel >= maxLevel)
		{
			return new List<ISurvivorsLvNodeData>();
		}
		List<ISurvivorsLvNodeData> list = new List<ISurvivorsLvNodeData>();
		for (int i = 1; i <= maxLevel; i++)
		{
			ESurvivorsLvState state = ESurvivorsLvState.Inactive;
			if (i <= curLevel)
			{
				state = ESurvivorsLvState.Activated;
			}
			else if (i <= curLevel + upLevel)
			{
				HighlightNodeLvList.Add(i);
			}
			SurvivorsLvNodeData item = new SurvivorsLvNodeData
			{
				Lv = i,
				IsImportant = importantNodeLevel.Contains(i),
				State = state
			};
			list.Add(item);
		}
		list.Reverse();
		return list;
	}

	private void RefreshPrice(VarDefinePb lastVarDefine, VarDefinePb newVarDefine)
	{
		RefreshPrice();
	}

	private void RefreshPrice()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			bool selfInteractive = SurvivorsRogueModel.Instance.BattleData.GetCurrencyCount() >= Data.CurPrice;
			CardItem?.RefreshCost(Data.CurPrice, bCreate: false, !Data.IsSell);
			((UUISelectableComponent)GetButton(1)).SetSelfInteractive(selfInteractive);
		}
	}

	public void RefreshPurchased(bool isPurchased)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		GetItem(6).SetUIActive(isPurchased);
		GetItem(7).SetUIActive(isPurchased);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(!isPurchased);
		GetItem(2).SetUIActive(!isPurchased && NeedLvInfo);
		GetItem(8).SetUIActive(!isPurchased && NeedLvInfo);
	}

	private void RefreshSelected(bool bSelected, bool preSelect = false)
	{
		if (!preSelect)
		{
			CardItem.SetSelected(bSelected);
		}
		if (Data.IsSell)
		{
			GetItem(9).SetUIActive(false);
			return;
		}
		bool flag = false;
		foreach (int highlightNodeLv in HighlightNodeLvList)
		{
			ESurvivorsLvState state = (bSelected ? ESurvivorsLvState.Highlight : ESurvivorsLvState.Inactive);
			SurvivorsRogueLvNode? layoutItemByKey = LvNodeLayout.GetLayoutItemByKey(highlightNodeLv);
			layoutItemByKey?.RefreshState(state);
			if (layoutItemByKey != null && layoutItemByKey.Data.IsImportant)
			{
				flag = true;
			}
		}
		int? num = ((HighlightNodeLvList.Count > 0) ? new int?(HighlightNodeLvList[HighlightNodeLvList.Count - 1]) : ((int?)null));
		if (num.HasValue)
		{
			UUIItem itemByKey = LvNodeLayout.GetItemByKey(num.Value);
			if (itemByKey != null)
			{
				GetItem(5).SetAnchorOffsetY(itemByKey.GetAnchorOffsetY());
			}
		}
		GetItem(9).SetUIActive(!preSelect & bSelected & flag);
		SetAnimOn(bSelected);
	}

	private void SetAnimOn(bool bOn)
	{
		if (bOn != AnimState)
		{
			AnimState = bOn;
			ArrowSequencePlayer.StopPlayingSequence();
			GetItem(5).SetUIActive(true);
			ArrowSequencePlayer.PlayLevelSequenceByName(bOn ? "Start" : "Close");
		}
	}

	public bool HasImportantNode()
	{
		foreach (int highlightNodeLv in HighlightNodeLvList)
		{
			SurvivorsRogueLvNode? layoutItemByKey = LvNodeLayout.GetLayoutItemByKey(highlightNodeLv);
			if (layoutItemByKey != null && layoutItemByKey.Data.IsImportant)
			{
				return true;
			}
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CPlayImportantNodeAnim_003Ed__32))]
	private UniTask PlayImportantNodeAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayImportantNodeAnim_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayImportantNodeAnim_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void OnSelected(bool fireEvent)
	{
		RefreshSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		RefreshSelected(bSelected: false);
	}

	public override object GetKey(GoodsDetail data, int displayIndex)
	{
		return data.SurvivorsGainData.IncId;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "EvolveBar")
		{
			UUIVerticalLayout? verticalLayout = GetVerticalLayout(3);
			UUIItem val = ((verticalLayout != null) ? ((ULGUIBehaviour)verticalLayout).GetRootComponent() : null);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
