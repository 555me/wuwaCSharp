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

public class MotorcycleArrowCollectionItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int ToggleRoot = 0;

		public const int TextureQualityBg = 1;

		public const int TextTitle = 2;

		public const int TextureIcon = 3;

		public const int TextCollectionType = 4;

		public const int SpriteTypeIcon = 5;

		public const int TextCollectionDesc = 6;

		public const int LockItem = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleArrowCollectionItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleArrowCollectionItem motorcycleArrowCollectionItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)motorcycleArrowCollectionItem).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
				motorcycleArrowCollectionItem.TextTitle = motorcycleArrowCollectionItem.GetText(2);
				motorcycleArrowCollectionItem.TextCollectionType = motorcycleArrowCollectionItem.GetText(4);
				motorcycleArrowCollectionItem.SpriteTypeIcon = motorcycleArrowCollectionItem.GetSprite(5);
				motorcycleArrowCollectionItem.TextCollectionDesc = motorcycleArrowCollectionItem.GetText(6);
				motorcycleArrowCollectionItem.TextureIcon = motorcycleArrowCollectionItem.GetTexture(3);
				motorcycleArrowCollectionItem.TextureQualityBg = motorcycleArrowCollectionItem.GetTexture(1);
				motorcycleArrowCollectionItem.LockItem = motorcycleArrowCollectionItem.GetItem(7);
				motorcycleArrowCollectionItem.LockItem.SetUIActive(false);
				motorcycleArrowCollectionItem.SequencePlayer = new LevelSequencePlayer(motorcycleArrowCollectionItem.RootItem);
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

	public MotorcycleArrowCollectionItemData CollectionData;

	public UUITexture TextureQualityBg;

	public UUIText TextTitle;

	public UUITexture TextureIcon;

	public UUIText TextCollectionType;

	public UUISprite SpriteTypeIcon;

	public UUIText TextCollectionDesc;

	public UUIItem LockItem;

	private LevelSequencePlayer? SequencePlayer;

	public Action<MotorcycleArrowCollectionItemData>? OnSelectCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggleRoot)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		SequencePlayer.PlaySequencePurely("Start");
	}

	public void UpdateData(MotorcycleArrowCollectionItemData collectionItemData, bool bRefresh)
	{
		CollectionData = collectionItemData;
		UpdateBgQuality();
		UpdateCollectionConfig();
		if (bRefresh)
		{
			SequencePlayer.PlaySequencePurely("Start");
		}
	}

	private void UpdateBgQuality()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigMotorFightQualityById.GetConfig(CollectionData.Config.Quality, true);
		MotorFightQuality value = config.Value;
		SetTextureByPath(value.DetailCardBg, TextureQualityBg);
	}

	private void UpdateCollectionConfig()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		MotorFightItem config = CollectionData.Config;
		GetText(2).ShowTextNew(config.Name);
		LguiUtil.Instance.SetLocalTextNew(TextCollectionDesc, config.Desc, config.DescParam());
		Nullable collectionTypeConfigById = MotorcycleArrowConfig.Instance.GetCollectionTypeConfigById(config.Type);
		UUIText textCollectionType = TextCollectionType;
		MotorFightItemType value = collectionTypeConfigById.Value;
		textCollectionType.ShowTextNew(value.Name);
		value = collectionTypeConfigById.Value;
		SetSpriteByPath(value.Icon, SpriteTypeIcon, setSize: false);
		SetTextureByPath(config.IconBig, TextureIcon);
	}

	public void SetTextureBgByResId(string resId, UUITexture uiTexture)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resId);
		SetTextureByPath(resourcePath, uiTexture);
	}

	public void SetSelect(bool select)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		EToggleState val = (EToggleState)(select ? 1 : 0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
	}

	public void OnClickToggleRoot(EToggleState check)
	{
		OnSelectCallback?.Invoke(CollectionData);
	}
}
