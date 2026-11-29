using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TAddBuffModeUnion
{
	public TAddBuffMode Type { get; set; }

	public object Value { get; set; }

	public TAddBuffModeUnion()
	{
		Type = TAddBuffMode.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAdsorbAddBuffT AsIAdsorbAddBuff()
	{
		return As<IAdsorbAddBuffT>();
	}

	public static TAddBuffModeUnion FromIAdsorbAddBuff(IAdsorbAddBuffT _iadsorbaddbuff)
	{
		return new TAddBuffModeUnion
		{
			Type = TAddBuffMode.IAdsorbAddBuff,
			Value = _iadsorbaddbuff
		};
	}

	public IFireBulletAddBuffT AsIFireBulletAddBuff()
	{
		return As<IFireBulletAddBuffT>();
	}

	public static TAddBuffModeUnion FromIFireBulletAddBuff(IFireBulletAddBuffT _ifirebulletaddbuff)
	{
		return new TAddBuffModeUnion
		{
			Type = TAddBuffMode.IFireBulletAddBuff,
			Value = _ifirebulletaddbuff
		};
	}

	public IImmediateAddBuffT AsIImmediateAddBuff()
	{
		return As<IImmediateAddBuffT>();
	}

	public static TAddBuffModeUnion FromIImmediateAddBuff(IImmediateAddBuffT _iimmediateaddbuff)
	{
		return new TAddBuffModeUnion
		{
			Type = TAddBuffMode.IImmediateAddBuff,
			Value = _iimmediateaddbuff
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAddBuffModeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAddBuffMode.IAdsorbAddBuff => IAdsorbAddBuff.Pack(builder, _o.AsIAdsorbAddBuff()).Value, 
			TAddBuffMode.IFireBulletAddBuff => IFireBulletAddBuff.Pack(builder, _o.AsIFireBulletAddBuff()).Value, 
			TAddBuffMode.IImmediateAddBuff => IImmediateAddBuff.Pack(builder, _o.AsIImmediateAddBuff()).Value, 
			_ => 0, 
		};
	}
}
