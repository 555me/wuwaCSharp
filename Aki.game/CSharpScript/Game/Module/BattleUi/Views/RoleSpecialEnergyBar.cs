using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.BattleUi.Views.Mecha;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class RoleSpecialEnergyBar
{
	private enum EVisibleReason
	{
		Role,
		Tag
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSpecialEnergyBar _003C_003E4__this;

		public BattleUiRoleData roleData;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSpecialEnergyBar roleSpecialEnergyBar = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014e;
				}
				roleSpecialEnergyBar.RoleData = roleData;
				SpecialEnergyBarInfo specialEnergyBarConfigByRoleData = roleSpecialEnergyBar.GetSpecialEnergyBarConfigByRoleData(roleData);
				if (specialEnergyBarConfigByRoleData != null)
				{
					List<UniTask> list = new List<UniTask> { roleSpecialEnergyBar.LoadByConfig(parentItem, roleData, 0, specialEnergyBarConfigByRoleData) };
					if (specialEnergyBarConfigByRoleData.TagEnergyBarIdMap != null)
					{
						Dictionary<int, int>.Enumerator enumerator = specialEnergyBarConfigByRoleData.TagEnergyBarIdMap.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								var (tagId, id) = enumerator.Current;
								roleSpecialEnergyBar.ListenForTagAddOrRemove(tagId, roleSpecialEnergyBar.OnTagChange);
								SpecialEnergyBarInfo specialEnergyBarInfo = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(id);
								if (specialEnergyBarInfo != null)
								{
									list.Add(roleSpecialEnergyBar.LoadByConfig(parentItem, roleData, tagId, specialEnergyBarInfo));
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
					}
					roleSpecialEnergyBar.RefreshVisibleByTag();
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_014e;
				}
				goto end_IL_000e;
				IL_014e:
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
	private struct _003CLoadByConfig_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarInfo config;

		public BattleUiRoleData roleData;

		public RoleSpecialEnergyBar _003C_003E4__this;

		public int tagId;

		public UUIItem parentItem;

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
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSpecialEnergyBar roleSpecialEnergyBar = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (!SpecialEnergyBarClassMap.TryGetValue(config.ExtraType, out Type value))
					{
						value = SpecialEnergyBarClassList[config.PrefabType];
					}
					SpecialEnergyBarBase specialEnergyBarBase = (SpecialEnergyBarBase)Activator.CreateInstance(value);
					specialEnergyBarBase.InitData(roleData, config);
					roleSpecialEnergyBar.EnergyBarMap[tagId] = specialEnergyBarBase;
					UniTask val = specialEnergyBarBase.InitByPathAsync(parentItem, config.PrefabPath);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadByConfig_003Ed__11>(ref val2, ref this);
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
	private static readonly Dictionary<int, Type> SpecialEnergyBarClassMap = new Dictionary<int, Type>
	{
		{
			11,
			typeof(SpecialEnergyBarChun)
		},
		{
			150402,
			typeof(SpecialEnergyBarDengDeng)
		},
		{
			110701,
			typeof(SpecialEnergyBarKeLaiTa)
		},
		{
			110702,
			typeof(SpecialEnergyBarKeLaiTaUltra)
		},
		{
			160600,
			typeof(SpecialEnergyBarLuoKeKe)
		},
		{
			120600,
			typeof(SpecialEnergyBarBuLanTe)
		},
		{
			150601,
			typeof(SpecialEnergyBarFeibi)
		},
		{
			160700,
			typeof(SpecialEnergyBarKanTeLeiLa)
		},
		{
			140600,
			typeof(SpecialEnergyBarWind)
		},
		{
			140700,
			typeof(SpecialEnergyBarXiaKong)
		},
		{
			150700,
			typeof(SpecialEnergyBarZanni)
		},
		{
			120700,
			typeof(SpecialEnergyBarLuPa)
		},
		{
			140900,
			typeof(SpecialEnergyBarKaTiXiYa)
		},
		{
			502100,
			typeof(SpecialEnergyBarMorphPlayUse)
		},
		{
			160800,
			typeof(SpecialEnergyBarFuLuoLuo)
		},
		{
			141000,
			typeof(SpecialEnergyBarYouNuo)
		},
		{
			130600,
			typeof(SpecialEnergyBarAoGuSiTa)
		},
		{
			141100,
			typeof(SpecialEnergyBarQiuYuan)
		},
		{
			120800,
			typeof(SpecialEnergyBarJiaBeiLiNa)
		},
		{
			130700,
			typeof(SpecialEnergyBarBuLing)
		},
		{
			121000,
			typeof(SpecialEnergyBarAiMiSi)
		},
		{
			150800,
			typeof(SpecialEnergyBarQianXiao)
		},
		{
			120900,
			typeof(SpecialEnergyBarMoNing)
		},
		{
			150900,
			typeof(SpecialEnergyBarLinNai)
		},
		{
			151001,
			typeof(SpecialEnergyBarLuhes)
		},
		{
			151100,
			typeof(SpecialEnergyBarLuXi)
		},
		{
			110801,
			typeof(SpecialEnergyBarFeiXue)
		},
		{
			110901,
			typeof(SpecialEnergyBarLuosela)
		},
		{
			800400,
			typeof(SpecialEnergyBarSuizhe)
		},
		{
			121101,
			typeof(SpecialEnergyBarDaniya)
		},
		{
			130800,
			typeof(SpecialEnergyBarRuibeika)
		},
		{
			141200,
			typeof(SpecialEnergyBarXigelika)
		},
		{
			130900,
			typeof(SpecialEnergyBarThunder)
		},
		{
			161001,
			typeof(SpecialEnergyBarXuanling)
		},
		{
			111001,
			typeof(SpecialEnergyBarSuisui)
		},
		{
			141300,
			typeof(SpecialEnergyBarQingXiao)
		},
		{
			121201,
			typeof(SpecialEnergyBarJingRan)
		},
		{
			131200,
			typeof(SpecialEnergyBarSuoMing)
		},
		{
			131100,
			typeof(SpecialEnergyBarXinYueHu)
		},
		{
			151202,
			typeof(SpecialEnergyBarLili)
		},
		{
			151300,
			typeof(SpecialEnergyBarLuxier)
		},
		{
			121300,
			typeof(SpecialEnergyBarAnna)
		},
		{
			710101,
			typeof(SpecialEnergyBarSuiKai)
		}
	};

	[StaticVariableRuleIgnore]
	private static readonly Type[] SpecialEnergyBarClassList = new Type[13]
	{
		typeof(SpecialEnergyBarPoint),
		typeof(SpecialEnergyBarSlot),
		typeof(SpecialEnergyBarPointGraduate),
		typeof(SpecialEnergyBarMorph),
		typeof(SpecialEnergyBarMorph),
		typeof(SpecialEnergyBarMorphCountDown),
		typeof(SpecialEnergyBarJianXin),
		typeof(SpecialEnergyBarSanHua),
		typeof(SpecialEnergyBarChiXia),
		typeof(SpecialEnergyBarMorphCountDown),
		typeof(SpecialEnergyBarMorphJinXi),
		typeof(SpecialEnergyBarXiangLiYao),
		typeof(SpecialEnergyBarZheZhi)
	};

	private BattleUiRoleData? RoleData;

	private readonly Dictionary<int, SpecialEnergyBarBase> EnergyBarMap = new Dictionary<int, SpecialEnergyBarBase>();

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__6))]
	public UniTask InitAsync(UUIItem parentItem, BattleUiRoleData roleData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.roleData = roleData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetVisible(bool visible)
	{
		foreach (SpecialEnergyBarBase value in EnergyBarMap.Values)
		{
			value.SetVisible(visible);
		}
	}

	public void Destroy()
	{
		ClearAllTagCountChangedCallback();
		foreach (SpecialEnergyBarBase value in EnergyBarMap.Values)
		{
			value.Destroy();
		}
		EnergyBarMap.Clear();
	}

	public void Tick(float delta)
	{
		foreach (SpecialEnergyBarBase value in EnergyBarMap.Values)
		{
			value.Tick(delta);
		}
	}

	private SpecialEnergyBarInfo? GetSpecialEnergyBarConfigByRoleData(BattleUiRoleData? roleData)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (roleData == null || roleData.EntityHandle?.Valid != true)
		{
			return null;
		}
		Nullable roleConfig = roleData.RoleConfig;
		if (!roleConfig.HasValue)
		{
			return null;
		}
		RoleInfo value = roleConfig.Value;
		int specialEnergyBarId = value.SpecialEnergyBarId;
		if (specialEnergyBarId == 0)
		{
			return null;
		}
		return BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(specialEnergyBarId);
	}

	[AsyncStateMachine(typeof(_003CLoadByConfig_003Ed__11))]
	private UniTask LoadByConfig(UUIItem parentItem, BattleUiRoleData roleData, int tagId, SpecialEnergyBarInfo config)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadByConfig_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.roleData = roleData;
		obj.tagId = tagId;
		obj.config = config;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadByConfig_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTagChange(int tagId, bool tagExists)
	{
		RefreshVisibleByTag(isTagChange: true);
	}

	private void RefreshVisibleByTag(bool isTagChange = false)
	{
		if (EnergyBarMap.Count <= 1)
		{
			EnergyBarMap.GetValueOrDefault(0)?.SetVisible(bVisible: true, 1);
			return;
		}
		BaseTagComponent baseTagComponent = RoleData?.GameplayTagComponent;
		int num = 0;
		foreach (int key in EnergyBarMap.Keys)
		{
			if (key != 0 && baseTagComponent != null && baseTagComponent.HasTag(key))
			{
				num = key;
				break;
			}
		}
		foreach (var (num3, specialEnergyBarBase2) in EnergyBarMap)
		{
			bool flag = num3 == num;
			specialEnergyBarBase2.SetVisible(flag, 1);
			if (isTagChange)
			{
				specialEnergyBarBase2.OnChangeVisibleByTagChange(flag);
			}
		}
	}

	private void ListenForTagAddOrRemove(int tagId, BaseTagComponent.TTagSwitchedCallback onTagChange)
	{
		ITagTask tagTask = RoleData?.GameplayTagComponent?.ListenForTagAddOrRemove(tagId, onTagChange);
		if (tagTask != null)
		{
			TagTaskList.Add(tagTask);
		}
	}

	private void ClearAllTagCountChangedCallback()
	{
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
	}
}
