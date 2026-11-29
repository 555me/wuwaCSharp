using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAddBuffMode_UnionUnion
{
	public IAddBuffMode_Union Type { get; set; }

	public object Value { get; set; }

	public IAddBuffMode_UnionUnion()
	{
		Type = IAddBuffMode_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAddBuffModeT AsIAddBuffMode()
	{
		return As<IAddBuffModeT>();
	}

	public static IAddBuffMode_UnionUnion FromIAddBuffMode(IAddBuffModeT _iaddbuffmode)
	{
		return new IAddBuffMode_UnionUnion
		{
			Type = IAddBuffMode_Union.IAddBuffMode,
			Value = _iaddbuffmode
		};
	}

	public IImmediateAddBuffT AsIImmediateAddBuff()
	{
		return As<IImmediateAddBuffT>();
	}

	public static IAddBuffMode_UnionUnion FromIImmediateAddBuff(IImmediateAddBuffT _iimmediateaddbuff)
	{
		return new IAddBuffMode_UnionUnion
		{
			Type = IAddBuffMode_Union.IImmediateAddBuff,
			Value = _iimmediateaddbuff
		};
	}

	public IAdsorbAddBuffT AsIAdsorbAddBuff()
	{
		return As<IAdsorbAddBuffT>();
	}

	public static IAddBuffMode_UnionUnion FromIAdsorbAddBuff(IAdsorbAddBuffT _iadsorbaddbuff)
	{
		return new IAddBuffMode_UnionUnion
		{
			Type = IAddBuffMode_Union.IAdsorbAddBuff,
			Value = _iadsorbaddbuff
		};
	}

	public IFireBulletAddBuffT AsIFireBulletAddBuff()
	{
		return As<IFireBulletAddBuffT>();
	}

	public static IAddBuffMode_UnionUnion FromIFireBulletAddBuff(IFireBulletAddBuffT _ifirebulletaddbuff)
	{
		return new IAddBuffMode_UnionUnion
		{
			Type = IAddBuffMode_Union.IFireBulletAddBuff,
			Value = _ifirebulletaddbuff
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAddBuffMode_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAddBuffMode_Union.IAddBuffMode => IAddBuffMode.Pack(builder, _o.AsIAddBuffMode()).Value, 
			IAddBuffMode_Union.IImmediateAddBuff => IImmediateAddBuff.Pack(builder, _o.AsIImmediateAddBuff()).Value, 
			IAddBuffMode_Union.IAdsorbAddBuff => IAdsorbAddBuff.Pack(builder, _o.AsIAdsorbAddBuff()).Value, 
			IAddBuffMode_Union.IFireBulletAddBuff => IFireBulletAddBuff.Pack(builder, _o.AsIFireBulletAddBuff()).Value, 
			_ => 0, 
		};
	}
}
