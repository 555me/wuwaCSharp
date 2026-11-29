using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IProjectorComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public int ProjectorPatternId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float RotationSpeed
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float DragRotationCoefficient
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int RotationTargetAnglesLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float MatchTolerance
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int BackgroundEntityId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IProjectorComponent GetRootAsIProjectorComponent(ByteBuffer _bb)
	{
		return GetRootAsIProjectorComponent(_bb, default);
	}

	public static IProjectorComponent GetRootAsIProjectorComponent(ByteBuffer _bb, IProjectorComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProjectorComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IVectorInfo? RotationTargetAngles(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IVectorInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IProjectorComponent> CreateIProjectorComponent(FlatBufferBuilder builder, bool Disabled = false, int ProjectorPatternId = 0, float RotationSpeed = 0f, float DragRotationCoefficient = 0f, VectorOffset RotationTargetAnglesOffset = default(VectorOffset), float MatchTolerance = 0f, int BackgroundEntityId = 0, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddBackgroundEntityId(builder, BackgroundEntityId);
		AddMatchTolerance(builder, MatchTolerance);
		AddRotationTargetAngles(builder, RotationTargetAnglesOffset);
		AddDragRotationCoefficient(builder, DragRotationCoefficient);
		AddRotationSpeed(builder, RotationSpeed);
		AddProjectorPatternId(builder, ProjectorPatternId);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIProjectorComponent(builder);
	}

	public static void StartIProjectorComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddProjectorPatternId(FlatBufferBuilder builder, int projectorPatternId)
	{
		builder.AddInt(1, projectorPatternId, 0);
	}

	public static void AddRotationSpeed(FlatBufferBuilder builder, float rotationSpeed)
	{
		builder.AddFloat(2, rotationSpeed, 0.0);
	}

	public static void AddDragRotationCoefficient(FlatBufferBuilder builder, float dragRotationCoefficient)
	{
		builder.AddFloat(3, dragRotationCoefficient, 0.0);
	}

	public static void AddRotationTargetAngles(FlatBufferBuilder builder, VectorOffset rotationTargetAnglesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, rotationTargetAnglesOffset.Value, 0);
	}

	public static VectorOffset CreateRotationTargetAnglesVector(FlatBufferBuilder builder, Offset<IVectorInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRotationTargetAnglesVectorBlock(FlatBufferBuilder builder, Offset<IVectorInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IVectorInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRotationTargetAnglesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IVectorInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IVectorInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRotationTargetAnglesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IVectorInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRotationTargetAnglesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddMatchTolerance(FlatBufferBuilder builder, float matchTolerance)
	{
		builder.AddFloat(5, matchTolerance, 0.0);
	}

	public static void AddBackgroundEntityId(FlatBufferBuilder builder, int backgroundEntityId)
	{
		builder.AddInt(6, backgroundEntityId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IProjectorComponent> EndIProjectorComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProjectorComponent>(builder.EndTable());
	}

	public IProjectorComponentT UnPack()
	{
		IProjectorComponentT projectorComponentT = new IProjectorComponentT();
		UnPackTo(projectorComponentT);
		return projectorComponentT;
	}

	public void UnPackTo(IProjectorComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ProjectorPatternId = ProjectorPatternId;
		_o.RotationSpeed = RotationSpeed;
		_o.DragRotationCoefficient = DragRotationCoefficient;
		_o.RotationTargetAngles = new List<IVectorInfoT>();
		for (int i = 0; i < RotationTargetAnglesLength; i++)
		{
			_o.RotationTargetAngles.Add(RotationTargetAngles(i).HasValue ? RotationTargetAngles(i).Value.UnPack() : null);
		}
		_o.MatchTolerance = MatchTolerance;
		_o.BackgroundEntityId = BackgroundEntityId;
		_o.NullMask = NullMask;
	}

	public static Offset<IProjectorComponent> Pack(FlatBufferBuilder builder, IProjectorComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset rotationTargetAnglesOffset = default;
		if (_o.RotationTargetAngles != null)
		{
			Offset<IVectorInfo>[] array = new Offset<IVectorInfo>[_o.RotationTargetAngles.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IVectorInfo.Pack(builder, _o.RotationTargetAngles[i]);
			}
			rotationTargetAnglesOffset = CreateRotationTargetAnglesVector(builder, array);
		}
		return CreateIProjectorComponent(builder, _o.Disabled, _o.ProjectorPatternId, _o.RotationSpeed, _o.DragRotationCoefficient, rotationTargetAnglesOffset, _o.MatchTolerance, _o.BackgroundEntityId, _o.NullMask);
	}
}
