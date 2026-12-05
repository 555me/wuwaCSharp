using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IProjectionMachinePhotoFilter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float DefaultParam1
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float DefaultParam2
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float TargetParam1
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

	public float TargetParam2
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IProjectionMachinePhotoFilter GetRootAsIProjectionMachinePhotoFilter(ByteBuffer _bb)
	{
		return GetRootAsIProjectionMachinePhotoFilter(_bb, default);
	}

	public static IProjectionMachinePhotoFilter GetRootAsIProjectionMachinePhotoFilter(ByteBuffer _bb, IProjectionMachinePhotoFilter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProjectionMachinePhotoFilter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IProjectionMachinePhotoFilter> CreateIProjectionMachinePhotoFilter(FlatBufferBuilder builder, float DefaultParam1 = 0f, float DefaultParam2 = 0f, float TargetParam1 = 0f, float TargetParam2 = 0f)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTargetParam2(builder, TargetParam2);
		AddTargetParam1(builder, TargetParam1);
		AddDefaultParam2(builder, DefaultParam2);
		AddDefaultParam1(builder, DefaultParam1);
		return EndIProjectionMachinePhotoFilter(builder);
	}

	public static void StartIProjectionMachinePhotoFilter(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDefaultParam1(FlatBufferBuilder builder, float defaultParam1)
	{
		builder.AddFloat(0, defaultParam1, 0.0);
	}

	public static void AddDefaultParam2(FlatBufferBuilder builder, float defaultParam2)
	{
		builder.AddFloat(1, defaultParam2, 0.0);
	}

	public static void AddTargetParam1(FlatBufferBuilder builder, float targetParam1)
	{
		builder.AddFloat(2, targetParam1, 0.0);
	}

	public static void AddTargetParam2(FlatBufferBuilder builder, float targetParam2)
	{
		builder.AddFloat(3, targetParam2, 0.0);
	}

	public static Offset<IProjectionMachinePhotoFilter> EndIProjectionMachinePhotoFilter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProjectionMachinePhotoFilter>(builder.EndTable());
	}

	public IProjectionMachinePhotoFilterT UnPack()
	{
		IProjectionMachinePhotoFilterT projectionMachinePhotoFilterT = new IProjectionMachinePhotoFilterT();
		UnPackTo(projectionMachinePhotoFilterT);
		return projectionMachinePhotoFilterT;
	}

	public void UnPackTo(IProjectionMachinePhotoFilterT _o)
	{
		_o.DefaultParam1 = DefaultParam1;
		_o.DefaultParam2 = DefaultParam2;
		_o.TargetParam1 = TargetParam1;
		_o.TargetParam2 = TargetParam2;
	}

	public static Offset<IProjectionMachinePhotoFilter> Pack(FlatBufferBuilder builder, IProjectionMachinePhotoFilterT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIProjectionMachinePhotoFilter(builder, _o.DefaultParam1, _o.DefaultParam2, _o.TargetParam1, _o.TargetParam2);
	}
}
