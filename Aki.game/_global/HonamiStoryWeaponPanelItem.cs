using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryWeaponPanelItem : UiPanelBase, IGridProxy<EHonamiStoryWeaponType>
{
	private enum EHonamiStoryWeaponPanelItemComponent
	{
		WeaponHorizontalLayout,
		WeaponToggleItem,
		TypeTitleText,
		TypeBgSprite
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EHonamiStoryWeaponType data;

		public HonamiStoryWeaponPanelItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryWeaponPanelItem honamiStoryWeaponPanelItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<HonamiStoryWeaponData> weaponDataListByType = HonamiStoryModel.Instance.GetWeaponDataListByType(data);
					List<IHonamiStoryWeaponToggleItemData> list = new List<IHonamiStoryWeaponToggleItemData>();
					if (!BARSPRITE_MAP.TryGetValue(data, out string value))
					{
						value = string.Empty;
					}
					string path = UiResourceConfig.Instance?.GetResourcePath(value) ?? string.Empty;
					honamiStoryWeaponPanelItem.SetSpriteByPath(path, honamiStoryWeaponPanelItem.GetSprite(3), setSize: false);
					int num2 = (int)data;
					string text = "HonamiStory_Weapon_Type_" + num2;
					UUIText? text2 = honamiStoryWeaponPanelItem.GetText(2);
					if (text2 != null)
					{
						text2.ShowTextNew(text);
					}
					bool flag = HonamiStoryUtil.CheckInHonamiStoryDungeon();
					weaponDataListByType.Sort((HonamiStoryWeaponData a, HonamiStoryWeaponData b) => a.WeaponId.CompareTo(b.WeaponId));
					List<HonamiStoryWeaponData>.Enumerator enumerator = weaponDataListByType.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							HonamiStoryWeaponData current = enumerator.Current;
							if (flag)
							{
								HonamiStoryRoleEquipData weaponEquipState = HonamiStoryModel.Instance.GetWeaponEquipState(current.WeaponId);
								if (weaponEquipState != null)
								{
									HonamiStoryWeaponToggleItemData item = new HonamiStoryWeaponToggleItemData
									{
										WeaponId = current.WeaponId,
										EquipData = weaponEquipState,
										UseWay = EHonamiStoryWeaponUseWay.Change
									};
									list.Add(item);
								}
							}
							else
							{
								HonamiStoryWeaponToggleItemData item2 = new HonamiStoryWeaponToggleItemData
								{
									WeaponId = current.WeaponId,
									EquipData = null,
									UseWay = EHonamiStoryWeaponUseWay.Change
								};
								list.Add(item2);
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
					UniTask val = honamiStoryWeaponPanelItem.WeaponHorizontalLayout.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__19>(ref val2, ref this);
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
	private static readonly Dictionary<EHonamiStoryWeaponType, string> BARSPRITE_MAP = new Dictionary<EHonamiStoryWeaponType, string>
	{
		{
			EHonamiStoryWeaponType.Attack,
			"SP_Offensive"
		},
		{
			EHonamiStoryWeaponType.Explore,
			"SP_Exploration"
		},
		{
			EHonamiStoryWeaponType.Support,
			"SP_Survivability"
		}
	};

	private Action<HonamiStoryWeaponToggleItem>? WeaponToggleCallBack;

	private GenericLayout<HonamiStoryWeaponToggleItem, IHonamiStoryWeaponToggleItemData> WeaponHorizontalLayout;

	public readonly List<HonamiStoryWeaponToggleItem> WeaponToggleList = new List<HonamiStoryWeaponToggleItem>();

	public IScrollViewDelegate<IGridProxy<EHonamiStoryWeaponType>, EHonamiStoryWeaponType>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		WeaponHorizontalLayout = new GenericLayout<HonamiStoryWeaponToggleItem, IHonamiStoryWeaponToggleItemData>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateWeaponToggleItem);
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__19))]
	public UniTask RefreshAsync(EHonamiStoryWeaponType data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void BindWeaponToggleClick(Action<HonamiStoryWeaponToggleItem> callback)
	{
		WeaponToggleCallBack = callback;
	}

	public IReadOnlyList<HonamiStoryWeaponToggleItem> GetWeaponToggleList()
	{
		return WeaponToggleList;
	}

	private HonamiStoryWeaponToggleItem CreateWeaponToggleItem()
	{
		HonamiStoryWeaponToggleItem honamiStoryWeaponToggleItem = new HonamiStoryWeaponToggleItem();
		if (WeaponToggleCallBack != null)
		{
			honamiStoryWeaponToggleItem.BindWeaponToggleClick(WeaponToggleCallBack);
		}
		WeaponToggleList.Add(honamiStoryWeaponToggleItem);
		return honamiStoryWeaponToggleItem;
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(EHonamiStoryWeaponType data, int gridIndex)
	{
		return GridIndex;
	}
}
