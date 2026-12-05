using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetFlowTemplate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool _Folded
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IFlowTemplateMode? TemplateMode
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowTemplateMode).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPosAndRot? TargetPos
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPosAndRot).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISetCameraAnim? CameraAnim
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISetCameraAnim).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? CameraOffset
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? CameraRotate
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICameraPosAndRot? CameraPosAndRot
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraPosAndRot).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICameraSetting? CameraSetting
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraSetting).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TShowTalkCameraMotion CameraMotionType
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return TShowTalkCameraMotion.NONE;
			}
			return (TShowTalkCameraMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IFlowTemplateBlurTransitionEffect? TransitionEffect
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowTemplateBlurTransitionEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ActorIndexArrayLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int InitialLookAtArrayLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ActorVisibilityArrayLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetFlowTemplate GetRootAsISetFlowTemplate(ByteBuffer _bb)
	{
		return GetRootAsISetFlowTemplate(_bb, default);
	}

	public static ISetFlowTemplate GetRootAsISetFlowTemplate(ByteBuffer _bb, ISetFlowTemplate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetFlowTemplate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CameraMotion<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IShowTalkCameraMotionPreset CameraMotionAsIShowTalkCameraMotionPreset()
	{
		return this.CameraMotion<IShowTalkCameraMotionPreset>().Value;
	}

	public IShowTalkCameraMotionTween CameraMotionAsIShowTalkCameraMotionTween()
	{
		return this.CameraMotion<IShowTalkCameraMotionTween>().Value;
	}

	public IFlowActorIndexData? ActorIndexArray(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(IFlowActorIndexData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IFlowTemplateInitialLookAt? InitialLookAtArray(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(IFlowTemplateInitialLookAt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActorVisibility? ActorVisibilityArray(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(IActorVisibility).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISetFlowTemplate> CreateISetFlowTemplate(FlatBufferBuilder builder, bool _folded = false, Offset<IFlowTemplateMode> TemplateModeOffset = default(Offset<IFlowTemplateMode>), Offset<IPosAndRot> TargetPosOffset = default(Offset<IPosAndRot>), Offset<ISetCameraAnim> CameraAnimOffset = default(Offset<ISetCameraAnim>), Offset<IVectorInfo> CameraOffsetOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> CameraRotateOffset = default(Offset<IVectorInfo>), Offset<ICameraPosAndRot> CameraPosAndRotOffset = default(Offset<ICameraPosAndRot>), Offset<ICameraSetting> CameraSettingOffset = default(Offset<ICameraSetting>), TShowTalkCameraMotion CameraMotion_type = TShowTalkCameraMotion.NONE, int CameraMotionOffset = 0, Offset<IFlowTemplateBlurTransitionEffect> TransitionEffectOffset = default(Offset<IFlowTemplateBlurTransitionEffect>), VectorOffset ActorIndexArrayOffset = default(VectorOffset), VectorOffset InitialLookAtArrayOffset = default(VectorOffset), VectorOffset ActorVisibilityArrayOffset = default(VectorOffset), float DelayTime = 0f, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(16);
		AddDelayTime(builder, DelayTime);
		AddActorVisibilityArray(builder, ActorVisibilityArrayOffset);
		AddInitialLookAtArray(builder, InitialLookAtArrayOffset);
		AddActorIndexArray(builder, ActorIndexArrayOffset);
		AddTransitionEffect(builder, TransitionEffectOffset);
		AddCameraMotion(builder, CameraMotionOffset);
		AddCameraSetting(builder, CameraSettingOffset);
		AddCameraPosAndRot(builder, CameraPosAndRotOffset);
		AddCameraRotate(builder, CameraRotateOffset);
		AddCameraOffset(builder, CameraOffsetOffset);
		AddCameraAnim(builder, CameraAnimOffset);
		AddTargetPos(builder, TargetPosOffset);
		AddTemplateMode(builder, TemplateModeOffset);
		AddNullMask(builder, NullMask);
		AddCameraMotionType(builder, CameraMotion_type);
		Add_Folded(builder, _folded);
		return EndISetFlowTemplate(builder);
	}

	public static void StartISetFlowTemplate(FlatBufferBuilder builder)
	{
		builder.StartTable(16);
	}

	public static void Add_Folded(FlatBufferBuilder builder, bool _Folded)
	{
		builder.AddBool(0, _Folded, false);
	}

	public static void AddTemplateMode(FlatBufferBuilder builder, Offset<IFlowTemplateMode> templateModeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, templateModeOffset.Value, 0);
	}

	public static void AddTargetPos(FlatBufferBuilder builder, Offset<IPosAndRot> targetPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, targetPosOffset.Value, 0);
	}

	public static void AddCameraAnim(FlatBufferBuilder builder, Offset<ISetCameraAnim> cameraAnimOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, cameraAnimOffset.Value, 0);
	}

	public static void AddCameraOffset(FlatBufferBuilder builder, Offset<IVectorInfo> cameraOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, cameraOffsetOffset.Value, 0);
	}

	public static void AddCameraRotate(FlatBufferBuilder builder, Offset<IVectorInfo> cameraRotateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, cameraRotateOffset.Value, 0);
	}

	public static void AddCameraPosAndRot(FlatBufferBuilder builder, Offset<ICameraPosAndRot> cameraPosAndRotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, cameraPosAndRotOffset.Value, 0);
	}

	public static void AddCameraSetting(FlatBufferBuilder builder, Offset<ICameraSetting> cameraSettingOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, cameraSettingOffset.Value, 0);
	}

	public static void AddCameraMotionType(FlatBufferBuilder builder, TShowTalkCameraMotion cameraMotionType)
	{
		builder.AddByte(8, (byte)cameraMotionType, (byte)0);
	}

	public static void AddCameraMotion(FlatBufferBuilder builder, int cameraMotionOffset)
	{
		builder.AddOffset(9, cameraMotionOffset, 0);
	}

	public static void AddTransitionEffect(FlatBufferBuilder builder, Offset<IFlowTemplateBlurTransitionEffect> transitionEffectOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, transitionEffectOffset.Value, 0);
	}

	public static void AddActorIndexArray(FlatBufferBuilder builder, VectorOffset actorIndexArrayOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, actorIndexArrayOffset.Value, 0);
	}

	public static VectorOffset CreateActorIndexArrayVector(FlatBufferBuilder builder, Offset<IFlowActorIndexData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorIndexArrayVectorBlock(FlatBufferBuilder builder, Offset<IFlowActorIndexData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IFlowActorIndexData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorIndexArrayVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IFlowActorIndexData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IFlowActorIndexData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorIndexArrayVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IFlowActorIndexData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorIndexArrayVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddInitialLookAtArray(FlatBufferBuilder builder, VectorOffset initialLookAtArrayOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, initialLookAtArrayOffset.Value, 0);
	}

	public static VectorOffset CreateInitialLookAtArrayVector(FlatBufferBuilder builder, Offset<IFlowTemplateInitialLookAt>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInitialLookAtArrayVectorBlock(FlatBufferBuilder builder, Offset<IFlowTemplateInitialLookAt>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IFlowTemplateInitialLookAt>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitialLookAtArrayVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IFlowTemplateInitialLookAt>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IFlowTemplateInitialLookAt>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitialLookAtArrayVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IFlowTemplateInitialLookAt>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInitialLookAtArrayVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddActorVisibilityArray(FlatBufferBuilder builder, VectorOffset actorVisibilityArrayOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, actorVisibilityArrayOffset.Value, 0);
	}

	public static VectorOffset CreateActorVisibilityArrayVector(FlatBufferBuilder builder, Offset<IActorVisibility>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorVisibilityArrayVectorBlock(FlatBufferBuilder builder, Offset<IActorVisibility>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorVisibility>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorVisibilityArrayVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorVisibility>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorVisibility>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorVisibilityArrayVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorVisibility>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorVisibilityArrayVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(14, delayTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(15, nullMask, (byte)0);
	}

	public static Offset<ISetFlowTemplate> EndISetFlowTemplate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetFlowTemplate>(builder.EndTable());
	}

	public ISetFlowTemplateT UnPack()
	{
		ISetFlowTemplateT setFlowTemplateT = new ISetFlowTemplateT();
		UnPackTo(setFlowTemplateT);
		return setFlowTemplateT;
	}

	public void UnPackTo(ISetFlowTemplateT _o)
	{
		_o._Folded = _Folded;
		_o.TemplateMode = (TemplateMode.HasValue ? TemplateMode.Value.UnPack() : null);
		_o.TargetPos = (TargetPos.HasValue ? TargetPos.Value.UnPack() : null);
		_o.CameraAnim = (CameraAnim.HasValue ? CameraAnim.Value.UnPack() : null);
		_o.CameraOffset = (CameraOffset.HasValue ? CameraOffset.Value.UnPack() : null);
		_o.CameraRotate = (CameraRotate.HasValue ? CameraRotate.Value.UnPack() : null);
		_o.CameraPosAndRot = (CameraPosAndRot.HasValue ? CameraPosAndRot.Value.UnPack() : null);
		_o.CameraSetting = (CameraSetting.HasValue ? CameraSetting.Value.UnPack() : null);
		_o.CameraMotion = new TShowTalkCameraMotionUnion();
		_o.CameraMotion.Type = CameraMotionType;
		switch (CameraMotionType)
		{
		case TShowTalkCameraMotion.IShowTalkCameraMotionPreset:
			_o.CameraMotion.Value = (this.CameraMotion<IShowTalkCameraMotionPreset>().HasValue ? this.CameraMotion<IShowTalkCameraMotionPreset>().Value.UnPack() : null);
			break;
		case TShowTalkCameraMotion.IShowTalkCameraMotionTween:
			_o.CameraMotion.Value = (this.CameraMotion<IShowTalkCameraMotionTween>().HasValue ? this.CameraMotion<IShowTalkCameraMotionTween>().Value.UnPack() : null);
			break;
		}
		_o.TransitionEffect = (TransitionEffect.HasValue ? TransitionEffect.Value.UnPack() : null);
		_o.ActorIndexArray = new List<IFlowActorIndexDataT>();
		for (int i = 0; i < ActorIndexArrayLength; i++)
		{
			_o.ActorIndexArray.Add(ActorIndexArray(i).HasValue ? ActorIndexArray(i).Value.UnPack() : null);
		}
		_o.InitialLookAtArray = new List<IFlowTemplateInitialLookAtT>();
		for (int j = 0; j < InitialLookAtArrayLength; j++)
		{
			_o.InitialLookAtArray.Add(InitialLookAtArray(j).HasValue ? InitialLookAtArray(j).Value.UnPack() : null);
		}
		_o.ActorVisibilityArray = new List<IActorVisibilityT>();
		for (int k = 0; k < ActorVisibilityArrayLength; k++)
		{
			_o.ActorVisibilityArray.Add(ActorVisibilityArray(k).HasValue ? ActorVisibilityArray(k).Value.UnPack() : null);
		}
		_o.DelayTime = DelayTime;
		_o.NullMask = NullMask;
	}

	public static Offset<ISetFlowTemplate> Pack(FlatBufferBuilder builder, ISetFlowTemplateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFlowTemplateMode> templateModeOffset = ((_o.TemplateMode == null) ? default(Offset<IFlowTemplateMode>) : IFlowTemplateMode.Pack(builder, _o.TemplateMode));
		Offset<IPosAndRot> targetPosOffset = ((_o.TargetPos == null) ? default(Offset<IPosAndRot>) : IPosAndRot.Pack(builder, _o.TargetPos));
		Offset<ISetCameraAnim> cameraAnimOffset = ((_o.CameraAnim == null) ? default(Offset<ISetCameraAnim>) : ISetCameraAnim.Pack(builder, _o.CameraAnim));
		Offset<IVectorInfo> cameraOffsetOffset = ((_o.CameraOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.CameraOffset));
		Offset<IVectorInfo> cameraRotateOffset = ((_o.CameraRotate == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.CameraRotate));
		Offset<ICameraPosAndRot> cameraPosAndRotOffset = ((_o.CameraPosAndRot == null) ? default(Offset<ICameraPosAndRot>) : ICameraPosAndRot.Pack(builder, _o.CameraPosAndRot));
		Offset<ICameraSetting> cameraSettingOffset = ((_o.CameraSetting == null) ? default(Offset<ICameraSetting>) : ICameraSetting.Pack(builder, _o.CameraSetting));
		TShowTalkCameraMotion cameraMotion_type = ((_o.CameraMotion != null) ? _o.CameraMotion.Type : TShowTalkCameraMotion.NONE);
		int cameraMotionOffset = ((_o.CameraMotion != null) ? TShowTalkCameraMotionUnion.Pack(builder, _o.CameraMotion) : 0);
		Offset<IFlowTemplateBlurTransitionEffect> transitionEffectOffset = ((_o.TransitionEffect == null) ? default(Offset<IFlowTemplateBlurTransitionEffect>) : IFlowTemplateBlurTransitionEffect.Pack(builder, _o.TransitionEffect));
		VectorOffset actorIndexArrayOffset = default;
		if (_o.ActorIndexArray != null)
		{
			Offset<IFlowActorIndexData>[] array = new Offset<IFlowActorIndexData>[_o.ActorIndexArray.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IFlowActorIndexData.Pack(builder, _o.ActorIndexArray[i]);
			}
			actorIndexArrayOffset = CreateActorIndexArrayVector(builder, array);
		}
		VectorOffset initialLookAtArrayOffset = default;
		if (_o.InitialLookAtArray != null)
		{
			Offset<IFlowTemplateInitialLookAt>[] array2 = new Offset<IFlowTemplateInitialLookAt>[_o.InitialLookAtArray.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IFlowTemplateInitialLookAt.Pack(builder, _o.InitialLookAtArray[j]);
			}
			initialLookAtArrayOffset = CreateInitialLookAtArrayVector(builder, array2);
		}
		VectorOffset actorVisibilityArrayOffset = default;
		if (_o.ActorVisibilityArray != null)
		{
			Offset<IActorVisibility>[] array3 = new Offset<IActorVisibility>[_o.ActorVisibilityArray.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IActorVisibility.Pack(builder, _o.ActorVisibilityArray[k]);
			}
			actorVisibilityArrayOffset = CreateActorVisibilityArrayVector(builder, array3);
		}
		return CreateISetFlowTemplate(builder, _o._Folded, templateModeOffset, targetPosOffset, cameraAnimOffset, cameraOffsetOffset, cameraRotateOffset, cameraPosAndRotOffset, cameraSettingOffset, cameraMotion_type, cameraMotionOffset, transitionEffectOffset, actorIndexArrayOffset, initialLookAtArrayOffset, actorVisibilityArrayOffset, _o.DelayTime, _o.NullMask);
	}
}
