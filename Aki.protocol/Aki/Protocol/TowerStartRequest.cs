using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TowerStartRequest)]
public sealed class TowerStartRequest : IMessage<TowerStartRequest>, IMessage, IEquatable<TowerStartRequest>, IDeepCloneable<TowerStartRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TowerConfigIdFieldNumber = 10;

	private int towerConfigId_;

	public const int FormationFieldNumber = 14;

	private static readonly FieldCodec<TowerRolePb> _repeated_formation_codec = FieldCodec.ForMessage<TowerRolePb>(114u, TowerRolePb.Parser);

	private readonly RepeatedField<TowerRolePb> formation_ = new RepeatedField<TowerRolePb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TowerConfigId
	{
		get
		{
			return towerConfigId_;
		}
		set
		{
			towerConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TowerRolePb> Formation => formation_;

	public static TowerStartRequest Create()
	{
		return new TowerStartRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerStartRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerStartRequest(TowerStartRequest other)
		: this()
	{
		towerConfigId_ = other.towerConfigId_;
		formation_ = other.formation_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerStartRequest Clone()
	{
		return new TowerStartRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerStartRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerStartRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TowerConfigId != other.TowerConfigId)
		{
			return false;
		}
		if (!formation_.Equals(other.formation_))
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
		if (TowerConfigId != 0)
		{
			num ^= TowerConfigId.GetHashCode();
		}
		num ^= ((object)formation_).GetHashCode();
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
		if (TowerConfigId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(TowerConfigId);
		}
		formation_.WriteTo(ref output, _repeated_formation_codec);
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
		if (TowerConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerConfigId);
		}
		num += formation_.CalculateSize(_repeated_formation_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerStartRequest other)
	{
		if (other != null)
		{
			if (other.TowerConfigId != 0)
			{
				TowerConfigId = other.TowerConfigId;
			}
			formation_.Add((IEnumerable<TowerRolePb>)other.formation_);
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
			case 80u:
				TowerConfigId = input.ReadInt32();
				break;
			case 114u:
				formation_.AddEntriesFrom(ref input, _repeated_formation_codec);
				break;
			}
		}
	}
}
