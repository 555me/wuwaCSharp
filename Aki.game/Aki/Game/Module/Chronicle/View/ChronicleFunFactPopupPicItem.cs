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

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleFunFactPopupPicItem : UiPanelBase
{
	private enum EItemComponents
	{
		TexPic,
		PnlPicLock,
		PnlPicUnfound
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleFunFactData funFactData;

		public ChronicleFunFactPopupPicItem _003C_003E4__this;

		private string _003CcoverImagePath_003E5__2;

		private UUITexture _003CtexPicture_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleFunFactPopupPicItem chronicleFunFactPopupPicItem = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					Nullable funFactConfig = funFactData.GetFunFactConfig();
					object obj;
					if (!funFactConfig.HasValue)
					{
						obj = null;
					}
					else
					{
						WanderingTrailsFunFact valueOrDefault = funFactConfig.GetValueOrDefault();
						obj = valueOrDefault.CoverImage;
					}
					if (obj == null)
					{
						obj = "";
					}
					_003CcoverImagePath_003E5__2 = (string)obj;
					ChronicleFunFactState state = funFactData.State;
					bool flag = state == ChronicleFunFactState.Lock;
					bool flag2 = state == ChronicleFunFactState.UnLock;
					bool flag3 = funFactData.ContentId == 50202;
					_003CtexPicture_003E5__3 = chronicleFunFactPopupPicItem.GetTexture(0);
					UUIItem? item = chronicleFunFactPopupPicItem.GetItem(1);
					if (item != null)
					{
						item.SetUIActive(!flag3 & flag);
					}
					UUIItem? item2 = chronicleFunFactPopupPicItem.GetItem(2);
					if (item2 != null)
					{
						item2.SetUIActive(!flag3 & flag2);
					}
					UUITexture val = _003CtexPicture_003E5__3;
					if (val != null)
					{
						((UUIItem)val).SetUIActive(flag3 || !flag);
					}
					UniTask val2 = chronicleFunFactPopupPicItem.RefreshBlurMaterial(_003CtexPicture_003E5__3, !flag3 & flag2);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__3>(ref val3, ref this);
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
				chronicleFunFactPopupPicItem.SetTextureByPath(_003CcoverImagePath_003E5__2, _003CtexPicture_003E5__3);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcoverImagePath_003E5__2 = null;
				_003CtexPicture_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcoverImagePath_003E5__2 = null;
			_003CtexPicture_003E5__3 = null;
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
	private struct _003CRefreshBlurMaterial_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUITexture texPicture;

		public bool needBlur;

		public ChronicleFunFactPopupPicItem _003C_003E4__this;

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
			ChronicleFunFactPopupPicItem chronicleFunFactPopupPicItem = _003C_003E4__this;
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
						UniTask val2 = chronicleFunFactPopupPicItem.SetTextureCustomMaterialAsync(resourcePath, texPicture);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBlurMaterial_003Ed__4>(ref val, ref this);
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

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Refresh(ChronicleFunFactData funFactData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshAsync(funFactData));
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__3))]
	private UniTask RefreshAsync(ChronicleFunFactData funFactData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.funFactData = funFactData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshBlurMaterial_003Ed__4))]
	private UniTask RefreshBlurMaterial(UUITexture? texPicture, bool needBlur)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBlurMaterial_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.texPicture = texPicture;
		obj.needBlur = needBlur;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBlurMaterial_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
