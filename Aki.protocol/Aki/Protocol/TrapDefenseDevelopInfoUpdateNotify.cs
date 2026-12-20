using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrapDefenseDevelopInfoUpdateNotify)]
public sealed class TrapDefenseDevelopInfoUpdateNotify : IMessage<TrapDefenseDevelopInfoUpdateNotify>, IMessage, IEquatable<TrapDefenseDevelopInfoUpdateNotify>, IDeepCloneable<TrapDefenseDevelopInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AuxiliariesFieldNumber = 15;

	private static readonly FieldCodec<TrapDefenseAuxiliaryInfo> _repeated_auxiliaries_codec = FieldCodec.ForMessage<TrapDefenseAuxiliaryInfo>(122u, TrapDefenseAuxiliaryInfo.Parser);

	private readonly RepeatedField<TrapDefenseAuxiliaryInfo> auxiliaries_ = new RepeatedField<TrapDefenseAuxiliaryInfo>();

	public const int BuildingsFieldNumber = 5;

	private static readonly FieldCodec<TrapDefenseBuildingInfo> _repeated_buildings_codec = FieldCodec.ForMessage<TrapDefenseBuildingInfo>(42u, TrapDefenseBuildingInfo.Parser);

	private readonly RepeatedField<TrapDefenseBuildingInfo> buildings_ = new RepeatedField<TrapDefenseBuildingInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrapDefenseAuxiliaryInfo> Auxiliaries => auxiliaries_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrapDefenseBuildingInfo> Buildings => buildings_;

	public static TrapDefenseDevelopInfoUpdateNotify Create()
	{
		return new TrapDefenseDevelopInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseDevelopInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseDevelopInfoUpdateNotify(TrapDefenseDevelopInfoUpdateNotify other)
		: this()
	{
		auxiliaries_ = other.auxiliaries_.Clone();
		buildings_ = other.buildings_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseDevelopInfoUpdateNotify Clone()
	{
		return new TrapDefenseDevelopInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseDevelopInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseDevelopInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!auxiliaries_.Equals(other.auxiliaries_))
		{
			return false;
		}
		if (!buildings_.Equals(other.buildings_))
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
		num ^= ((object)auxiliaries_).GetHashCode();
		num ^= ((object)buildings_).GetHashCode();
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
		buildings_.WriteTo(ref output, _repeated_buildings_codec);
		auxiliaries_.WriteTo(ref output, _repeated_auxiliaries_codec);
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
		num += auxiliaries_.CalculateSize(_repeated_auxiliaries_codec);
		num += buildings_.CalculateSize(_repeated_buildings_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseDevelopInfoUpdateNotify other)
	{
		if (other != null)
		{
			auxiliaries_.Add((IEnumerable<TrapDefenseAuxiliaryInfo>)other.auxiliaries_);
			buildings_.Add((IEnumerable<TrapDefenseBuildingInfo>)other.buildings_);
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 42u:
				buildings_.AddEntriesFrom(ref input, _repeated_buildings_codec);
				break;
			case 122u:
				auxiliaries_.AddEntriesFrom(ref input, _repeated_auxiliaries_codec);
				break;
			}
		}
	}
}
