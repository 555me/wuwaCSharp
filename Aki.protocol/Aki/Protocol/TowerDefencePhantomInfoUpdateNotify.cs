using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TowerDefencePhantomInfoUpdateNotify)]
public sealed class TowerDefencePhantomInfoUpdateNotify : IMessage<TowerDefencePhantomInfoUpdateNotify>, IMessage, IEquatable<TowerDefencePhantomInfoUpdateNotify>, IDeepCloneable<TowerDefencePhantomInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomsFieldNumber = 15;

	private static readonly FieldCodec<TowerDefencePhantomInfo> _repeated_phantoms_codec = FieldCodec.ForMessage<TowerDefencePhantomInfo>(122u, TowerDefencePhantomInfo.Parser);

	private readonly RepeatedField<TowerDefencePhantomInfo> phantoms_ = new RepeatedField<TowerDefencePhantomInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TowerDefencePhantomInfo> Phantoms => phantoms_;

	public static TowerDefencePhantomInfoUpdateNotify Create()
	{
		return new TowerDefencePhantomInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefencePhantomInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefencePhantomInfoUpdateNotify(TowerDefencePhantomInfoUpdateNotify other)
		: this()
	{
		phantoms_ = other.phantoms_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefencePhantomInfoUpdateNotify Clone()
	{
		return new TowerDefencePhantomInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerDefencePhantomInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerDefencePhantomInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!phantoms_.Equals(other.phantoms_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ((object)phantoms_).GetHashCode();
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		phantoms_.WriteTo(ref output, _repeated_phantoms_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += phantoms_.CalculateSize(_repeated_phantoms_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerDefencePhantomInfoUpdateNotify other)
	{
		if (other != null)
		{
			phantoms_.Add((IEnumerable<TowerDefencePhantomInfo>)other.phantoms_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			if (num != 122)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				phantoms_.AddEntriesFrom(ref input, _repeated_phantoms_codec);
			}
		}
	}
}
