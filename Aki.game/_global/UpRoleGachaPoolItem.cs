using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class UpRoleGachaPoolItem : GachaPoolItem
{
	private enum EComponent
	{
		ContentTexture,
		DescItem,
		ContentBgTexture,
		ThemeTextTexture,
		EffectPanel,
		EffectNiagara
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UpRoleGachaPoolItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UpRoleGachaPoolItem upRoleGachaPoolItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					upRoleGachaPoolItem.DescComponent = new RoleDescribeComponent();
					UniTask val = upRoleGachaPoolItem.DescComponent.CreateThenShowByActorAsync(((UActorComponent)upRoleGachaPoolItem.GetItem(1)).GetOwner());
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

	private RoleDescribeComponent? DescComponent;

	public UpRoleGachaPoolItem(GachaDefine.EGachaViewType gachaType)
		: base(gachaType)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUINiagara));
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

	public override void Refresh()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		if (!GachaViewInfo.HasValue)
		{
			return;
		}
		GachaViewInfo value = GachaViewInfo.Value;
		int gachaTextureInfoId = value.GetShowIdListArray()[0];
		DescComponent.Update(gachaTextureInfoId, GachaType != GachaDefine.EGachaViewType.NewPlayerCustom);
		UUITexture contentTexture = GetTexture(0);
		value = GachaViewInfo.Value;
		SetTextureByPath(value.ContentTexturePath, contentTexture, null, (bool _) =>
		{
			((UUITextureBase)contentTexture).SetSizeFromTexture();
		});
		value = GachaViewInfo.Value;
		SetTextureByPath(value.TextTexture, GetTexture(3));
		UUITexture contentBgTexture = GetTexture(2);
		value = GachaViewInfo.Value;
		SetTextureByPath(value.ContentTextureBgPath, contentBgTexture, null, (bool _) =>
		{
			((UUITextureBase)contentBgTexture).SetSizeFromTexture();
		});
		value = GachaViewInfo.Value;
		bool flag = !StringUtils.IsBlank(value.EffectPath);
		GetItem(4).SetUIActive(flag);
		if (flag)
		{
			value = GachaViewInfo.Value;
			SetNiagaraSystemByPath(value.EffectPath, GetUiNiagara(5));
			value = GachaViewInfo.Value;
			if (value.EffectLocation.HasValue)
			{
				UUIItem? item = GetItem(4);
				value = GachaViewInfo.Value;
				Vector value2 = value.EffectLocation.Value;
				item.SetAnchorOffsetX(value2.X);
				UUIItem? item2 = GetItem(4);
				value = GachaViewInfo.Value;
				value2 = value.EffectLocation.Value;
				item2.SetAnchorOffsetY(value2.Y);
			}
		}
	}

	public void SetDescUiActive(bool bActive)
	{
		DescComponent.SetUiActive(bActive);
	}
}
