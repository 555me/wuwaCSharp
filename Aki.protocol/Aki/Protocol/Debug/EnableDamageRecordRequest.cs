using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Debug;

[NetMessage(EMessageId.EnableDamageRecordRequest)]
public sealed class EnableDamageRecordRequest : IMessage<EnableDamageRecordRequest>, IMessage, IEquatable<EnableDamageRecordRequest>, IDeepCloneable<EnableDamageRecordRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EnableFieldNumber = 4;

	private bool enable_;

	public const int DamageRandomSeedFieldNumber = 15;

	private int damageRandomSeed_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Enable
	{
		get
		{
			return enable_;
		}
		set
		{
			enable_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DamageRandomSeed
	{
		get
		{
			return damageRandomSeed_;
		}
		set
		{
			damageRandomSeed_ = value;
		}
	}

	public static EnableDamageRecordRequest Create()
	{
		return new EnableDamageRecordRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnableDamageRecordRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnableDamageRecordRequest(EnableDamageRecordRequest other)
		: this()
	{
		enable_ = other.enable_;
		damageRandomSeed_ = other.damageRandomSeed_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnableDamageRecordRequest Clone()
	{
		return new EnableDamageRecordRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EnableDamageRecordRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EnableDamageRecordRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Enable != other.Enable)
		{
			return false;
		}
		if (DamageRandomSeed != other.DamageRandomSeed)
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
		if (Enable)
		{
			num ^= Enable.GetHashCode();
		}
		if (DamageRandomSeed != 0)
		{
			num ^= DamageRandomSeed.GetHashCode();
		}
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
		if (Enable)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(Enable);
		}
		if (DamageRandomSeed != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(DamageRandomSeed);
		}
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
		if (Enable)
		{
			num += 2;
		}
		if (DamageRandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DamageRandomSeed);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EnableDamageRecordRequest other)
	{
		if (other != null)
		{
			if (other.Enable)
			{
				Enable = other.Enable;
			}
			if (other.DamageRandomSeed != 0)
			{
				DamageRandomSeed = other.DamageRandomSeed;
			}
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
			case 32u:
				Enable = input.ReadBool();
				break;
			case 120u:
				DamageRandomSeed = input.ReadInt32();
				break;
			}
		}
	}
}
