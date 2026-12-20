using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleFunFactRoleItem : GridProxyAbstract<ChronicleFunFactData>
{
	private enum EItemComponents
	{
		BtnItem,
		PnlLock,
		PnlUnFound,
		TexShowPicture,
		TxtTitle,
		SprFinish
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshBlurMaterial_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUITexture texPicture;

		public bool needBlur;

		public ChronicleFunFactRoleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleFunFactRoleItem chronicleFunFactRoleItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				}
				if (texPicture != null)
				{
					if (needBlur)
					{
						string resourcePath = UiResourceConfig.Instance.GetResourcePath("MI_LGUI_TextureBlur");
						UniTask val2 = chronicleFunFactRoleItem.SetTextureCustomMaterialAsync(resourcePath, texPicture);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBlurMaterial_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_0092;
					}
					((UUIBatchGeometryRenderable)texPicture).SetCustomUIMaterial((UMaterialInterface)null);
				}
				goto end_IL_000e;
				IL_0092:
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
	private struct _003CRefreshPicture_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleFunFactRoleItem _003C_003E4__this;

		public UUITexture texPicture;

		public bool needBlur;

		public string imagePath;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleFunFactRoleItem chronicleFunFactRoleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = chronicleFunFactRoleItem.RefreshBlurMaterial(texPicture, needBlur);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPicture_003Ed__5>(ref val2, ref this);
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
				if (texPicture != null)
				{
					chronicleFunFactRoleItem.SetTextureByPath(imagePath, texPicture);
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

	public Action<ChronicleFunFactData>? OnClickRoleCallBack;

	private ChronicleFunFactData? FunFactData;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickRoleBtn));
		BtnBindInfo = list2;
	}

	public override void Refresh(ChronicleFunFactData data, bool isSelected, int gridIndex)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		FunFactData = data;
		Nullable funFactConfig = data.GetFunFactConfig();
		ChronicleFunFactState state = data.State;
		bool flag = state == ChronicleFunFactState.Lock;
		bool flag2 = state == ChronicleFunFactState.UnLock;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(flag2);
		}
		((UUIItem)GetSprite(5)).SetUIActive(state == ChronicleFunFactState.Finished);
		UUIText text = GetText(4);
		WanderingTrailsFunFact valueOrDefault;
		if (text != null)
		{
			LguiUtil instance = LguiUtil.Instance;
			object obj;
			if (!funFactConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = funFactConfig.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			if (obj == null)
			{
				obj = "";
			}
			instance.SetLocalTextNew(text, (string?)obj);
		}
		UUITexture? texture2 = GetTexture(3);
		object obj2;
		if (!funFactConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = funFactConfig.GetValueOrDefault();
			obj2 = valueOrDefault.EnterImage;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		UniTaskExtensions.Forget(RefreshPicture(texture2, (string)obj2, flag2));
	}

	[AsyncStateMachine(typeof(_003CRefreshPicture_003Ed__5))]
	private UniTask RefreshPicture(UUITexture? texPicture, string imagePath, bool needBlur)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPicture_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.texPicture = texPicture;
		obj.imagePath = imagePath;
		obj.needBlur = needBlur;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPicture_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshBlurMaterial_003Ed__6))]
	private UniTask RefreshBlurMaterial(UUITexture? texPicture, bool needBlur)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBlurMaterial_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.texPicture = texPicture;
		obj.needBlur = needBlur;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBlurMaterial_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickRoleBtn()
	{
		if (FunFactData != null)
		{
			OnClickRoleCallBack?.Invoke(FunFactData);
		}
	}
}
