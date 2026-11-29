using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrapDefenseSyncGainingGroupsNotify)]
public sealed class TrapDefenseSyncGainingGroupsNotify : IMessage<TrapDefenseSyncGainingGroupsNotify>, IMessage, IEquatable<TrapDefenseSyncGainingGroupsNotify>, IDeepCloneable<TrapDefenseSyncGainingGroupsNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GainingInfosFieldNumber = 12;

	private static readonly FieldCodec<TrapDefenseGainingInfo> _repeated_gainingInfos_codec = FieldCodec.ForMessage<TrapDefenseGainingInfo>(98u, TrapDefenseGainingInfo.Parser);

	private readonly RepeatedField<TrapDefenseGainingInfo> gainingInfos_ = new RepeatedField<TrapDefenseGainingInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrapDefenseGainingInfo> GainingInfos => gainingInfos_;

	public static TrapDefenseSyncGainingGroupsNotify Create()
	{
		return new TrapDefenseSyncGainingGroupsNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSyncGainingGroupsNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSyncGainingGroupsNotify(TrapDefenseSyncGainingGroupsNotify other)
		: this()
	{
		gainingInfos_ = other.gainingInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSyncGainingGroupsNotify Clone()
	{
		return new TrapDefenseSyncGainingGroupsNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseSyncGainingGroupsNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseSyncGainingGroupsNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!gainingInfos_.Equals(other.gainingInfos_))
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
		num ^= ((object)gainingInfos_).GetHashCode();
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
		gainingInfos_.WriteTo(ref output, _repeated_gainingInfos_codec);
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
		num += gainingInfos_.CalculateSize(_repeated_gainingInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseSyncGainingGroupsNotify other)
	{
		if (other != null)
		{
			gainingInfos_.Add((IEnumerable<TrapDefenseGainingInfo>)other.gainingInfos_);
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
			if (num != 98)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				gainingInfos_.AddEntriesFrom(ref input, _repeated_gainingInfos_codec);
			}
		}
	}
}
