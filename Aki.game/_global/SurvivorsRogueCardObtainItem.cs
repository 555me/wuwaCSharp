using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class SurvivorsRogueCardObtainItem : SurvivorsRogueCardScrollItemBase<GoodsDetail>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueCardObtainItem _003C_003E4__this;

		public GoodsDetail data;

		public bool isSelected;

		public int gridIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardObtainItem survivorsRogueCardObtainItem = _003C_003E4__this;
			try
			{
				SurvivorsGainData survivorsGainData;
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					survivorsRogueCardObtainItem.GoodData = data;
					survivorsGainData = data.SurvivorsGainData;
					if (survivorsGainData != null)
					{
						switch (((object)survivorsGainData.DataCase/*cast due to constrained. prefix*/).ToString())
						{
						case "Proto_SurvivorsRoleLv":
							break;
						case "Proto_SurvivorsWeaponLv":
							goto IL_0118;
						case "Proto_SurvivorsWeapon":
							goto IL_0186;
						case "Proto_SurvivorsToken":
							goto IL_01f1;
						default:
							goto end_IL_000f;
						}
						val2 = survivorsRogueCardObtainItem.RefreshRoleLv(survivorsGainData, gridIndex);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_010c;
					}
					survivorsRogueCardObtainItem.SetSelected(isSelected, bFireEvent: false, bForce: true);
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010c;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017a;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e8;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0250;
					}
					IL_01e8:
					val.GetResult();
					break;
					IL_0118:
					val2 = survivorsRogueCardObtainItem.RefreshWeaponLv(survivorsGainData, gridIndex);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_017a;
					IL_01f1:
					val2 = survivorsRogueCardObtainItem.RefreshNewItem(survivorsGainData, gridIndex);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_0250;
					IL_010c:
					val.GetResult();
					break;
					IL_0250:
					val.GetResult();
					break;
					IL_0186:
					val2 = survivorsRogueCardObtainItem.RefreshNewWeapon(survivorsGainData, gridIndex);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_01e8;
					IL_017a:
					val.GetResult();
					break;
					end_IL_000f:
					break;
				}
				survivorsRogueCardObtainItem.SetSelected(isSelected, bFireEvent: false, bForce: true);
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
	private struct _003CRefreshNewItem_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsGainData gainData;

		public int gridIndex;

		public SurvivorsRogueCardObtainItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardObtainItem survivorsRogueCardObtainItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int configId = gainData.ConfigId;
					Nullable survivorsItem = SurvivorsRogueConfig.Instance.GetSurvivorsItem(configId);
					SurvivorsRogueItemCard survivorsRogueItemCard = new SurvivorsRogueItemCard
					{
						Type = ESurvivorsRogueItemType.Normal,
						Id = configId,
						IncId = gainData.IncId,
						Index = gridIndex
					};
					SurvivorsItem value = survivorsItem.Value;
					survivorsRogueItemCard.QualityId = value.Quality;
					value = survivorsItem.Value;
					survivorsRogueItemCard.TitleId = value.Name;
					value = survivorsItem.Value;
					survivorsRogueItemCard.DescId = value.Desc;
					survivorsRogueItemCard.UseToggle = true;
					survivorsRogueItemCard.IsLevelUp = false;
					SurvivorsRogueItemCard data = survivorsRogueItemCard;
					UniTask val = survivorsRogueCardObtainItem.Apply(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshNewItem_003Ed__5>(ref val2, ref this);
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
	private struct _003CRefreshNewWeapon_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsGainData gainData;

		public int gridIndex;

		public SurvivorsRogueCardObtainItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardObtainItem survivorsRogueCardObtainItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int configId = gainData.ConfigId;
					SurvivorsWeapon survivorsWeapon = gainData.SurvivorsWeapon;
					Nullable survivorsWeapon2 = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(configId);
					Nullable survivorsWeaponDefaultEvolve = SurvivorsRogueConfig.Instance.GetSurvivorsWeaponDefaultEvolve(configId);
					SurvivorsRogueWeaponCard survivorsRogueWeaponCard = new SurvivorsRogueWeaponCard
					{
						Type = ESurvivorsRogueItemType.Weapon,
						Id = configId,
						IncId = gainData.IncId,
						Index = gridIndex
					};
					SurvivorsWeaponEvolve value = survivorsWeaponDefaultEvolve.Value;
					survivorsRogueWeaponCard.QualityId = value.Quality;
					SurvivorsWeapon value2 = survivorsWeapon2.Value;
					survivorsRogueWeaponCard.TitleId = value2.Name;
					value = survivorsWeaponDefaultEvolve.Value;
					survivorsRogueWeaponCard.DescId = value.Describe;
					survivorsRogueWeaponCard.UseToggle = true;
					survivorsRogueWeaponCard.TagId = "SurvivorsCard_WeaponLvTag";
					survivorsRogueWeaponCard.TagParams = new string[1] { survivorsWeapon.Level.ToString() };
					survivorsRogueWeaponCard.IsLevelUp = false;
					survivorsRogueWeaponCard.WeaponBondInfo = true;
					SurvivorsRogueWeaponCard data = survivorsRogueWeaponCard;
					UniTask val = survivorsRogueCardObtainItem.Apply(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshNewWeapon_003Ed__4>(ref val2, ref this);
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
	private struct _003CRefreshRoleLv_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsGainData gainData;

		public int gridIndex;

		public SurvivorsRogueCardObtainItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardObtainItem survivorsRogueCardObtainItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					SurvivorsRoleLv survivorsRoleLv = gainData.SurvivorsRoleLv;
					Nullable survivorsRole = SurvivorsRogueConfig.Instance.GetSurvivorsRole(survivorsRoleLv.RoleId);
					Nullable survivorsRoleLv2 = SurvivorsRogueConfig.Instance.GetSurvivorsRoleLv(gainData.ConfigId);
					RoleModel instance = RoleModel.Instance;
					SurvivorsRole value = survivorsRole.Value;
					RoleDataBase roleDataById = instance.GetRoleDataById(value.TrialRoleId);
					SurvivorsRogueCharacterCard survivorsRogueCharacterCard = new SurvivorsRogueCharacterCard
					{
						Type = ESurvivorsRogueItemType.Character,
						Id = survivorsRoleLv.RoleId,
						IncId = gainData.IncId,
						Index = gridIndex
					};
					SurvivorsRoleLv value2 = survivorsRoleLv2.Value;
					survivorsRogueCharacterCard.QualityId = value2.Quality;
					survivorsRogueCharacterCard.TitleText = roleDataById.GetName();
					value2 = survivorsRoleLv2.Value;
					survivorsRogueCharacterCard.DescId = value2.Describe;
					survivorsRogueCharacterCard.UseToggle = true;
					survivorsRogueCharacterCard.IsLevelUp = true;
					value2 = survivorsRoleLv2.Value;
					survivorsRogueCharacterCard.PropertyId = value2.PropertyId;
					value2 = survivorsRoleLv2.Value;
					survivorsRogueCharacterCard.LvUpCount = value2.Level;
					survivorsRogueCharacterCard.TagVisible = false;
					SurvivorsRogueCharacterCard data = survivorsRogueCharacterCard;
					UniTask val = survivorsRogueCardObtainItem.Apply(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleLv_003Ed__2>(ref val2, ref this);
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
	private struct _003CRefreshWeaponLv_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsGainData gainData;

		public int gridIndex;

		public SurvivorsRogueCardObtainItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueCardObtainItem survivorsRogueCardObtainItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					SurvivorsWeaponLv survivorsWeaponLv = gainData.SurvivorsWeaponLv;
					Nullable survivorsWeapon = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(survivorsWeaponLv.WeaponId);
					Nullable survivorsWeaponLv2 = SurvivorsRogueConfig.Instance.GetSurvivorsWeaponLv(gainData.ConfigId);
					SurvivorsRogueWeaponCard survivorsRogueWeaponCard = new SurvivorsRogueWeaponCard
					{
						Type = ESurvivorsRogueItemType.Weapon,
						Id = survivorsWeaponLv.WeaponId,
						IncId = gainData.IncId,
						Index = gridIndex
					};
					SurvivorsWeaponLv value = survivorsWeaponLv2.Value;
					survivorsRogueWeaponCard.QualityId = value.Quality;
					SurvivorsWeapon value2 = survivorsWeapon.Value;
					survivorsRogueWeaponCard.TitleId = value2.Name;
					value = survivorsWeaponLv2.Value;
					survivorsRogueWeaponCard.DescId = value.Describe;
					survivorsRogueWeaponCard.UseToggle = true;
					survivorsRogueWeaponCard.IsLevelUp = true;
					value = survivorsWeaponLv2.Value;
					survivorsRogueWeaponCard.PropertyId = value.PropertyId;
					value = survivorsWeaponLv2.Value;
					survivorsRogueWeaponCard.LvUpCount = value.Level;
					survivorsRogueWeaponCard.TagVisible = false;
					SurvivorsRogueWeaponCard data = survivorsRogueWeaponCard;
					UniTask val = survivorsRogueCardObtainItem.Apply(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshWeaponLv_003Ed__3>(ref val2, ref this);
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

	protected GoodsDetail GoodData;

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__1))]
	public override UniTask RefreshAsync(GoodsDetail data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.isSelected = isSelected;
		obj.gridIndex = gridIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleLv_003Ed__2))]
	private UniTask RefreshRoleLv(SurvivorsGainData gainData, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleLv_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gainData = gainData;
		obj.gridIndex = gridIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleLv_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshWeaponLv_003Ed__3))]
	private UniTask RefreshWeaponLv(SurvivorsGainData gainData, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshWeaponLv_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gainData = gainData;
		obj.gridIndex = gridIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshWeaponLv_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshNewWeapon_003Ed__4))]
	private UniTask RefreshNewWeapon(SurvivorsGainData gainData, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshNewWeapon_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gainData = gainData;
		obj.gridIndex = gridIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshNewWeapon_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshNewItem_003Ed__5))]
	private UniTask RefreshNewItem(SurvivorsGainData gainData, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshNewItem_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gainData = gainData;
		obj.gridIndex = gridIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshNewItem_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, fireEvent);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, fireEvent);
	}

	public override object GetKey(GoodsDetail data, int gridIndex)
	{
		return data.SurvivorsGainData.IncId;
	}
}
