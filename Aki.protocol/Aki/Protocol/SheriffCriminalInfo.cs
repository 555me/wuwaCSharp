using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SheriffCriminalInfo : IMessage<SheriffCriminalInfo>, IMessage, IEquatable<SheriffCriminalInfo>, IDeepCloneable<SheriffCriminalInfo>, IBufferMessage
{
	private static readonly MessageParser<SheriffCriminalInfo> _parser = new MessageParser<SheriffCriminalInfo>((Func<SheriffCriminalInfo>)(() => new SheriffCriminalInfo()));

	private UnknownFieldSet _unknownFields;

	public const int CriminalIdFieldNumber = 1;

	private int criminalId_;

	public const int StateFieldNumber = 2;

	private int state_;

	public const int IdentityIdFieldNumber = 3;

	private int identityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SheriffCriminalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CriminalId
	{
		get
		{
			return criminalId_;
		}
		set
		{
			criminalId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IdentityId
	{
		get
		{
			return identityId_;
		}
		set
		{
			identityId_ = value;
		}
	}

	public static SheriffCriminalInfo Create()
	{
		return new SheriffCriminalInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SheriffCriminalInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SheriffCriminalInfo(SheriffCriminalInfo other)
		: this()
	{
		criminalId_ = other.criminalId_;
		state_ = other.state_;
		identityId_ = other.identityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SheriffCriminalInfo Clone()
	{
		return new SheriffCriminalInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SheriffCriminalInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SheriffCriminalInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CriminalId != other.CriminalId)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (IdentityId != other.IdentityId)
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
		if (CriminalId != 0)
		{
			num ^= CriminalId.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (IdentityId != 0)
		{
			num ^= IdentityId.GetHashCode();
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
		if (CriminalId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CriminalId);
		}
		if (State != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(State);
		}
		if (IdentityId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(IdentityId);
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
		if (CriminalId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CriminalId);
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (IdentityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IdentityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SheriffCriminalInfo other)
	{
		if (other != null)
		{
			if (other.CriminalId != 0)
			{
				CriminalId = other.CriminalId;
			}
			if (other.State != 0)
			{
				State = other.State;
			}
			if (other.IdentityId != 0)
			{
				IdentityId = other.IdentityId;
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
			case 8u:
				CriminalId = input.ReadInt32();
				break;
			case 16u:
				State = input.ReadInt32();
				break;
			case 24u:
				IdentityId = input.ReadInt32();
				break;
			}
		}
	}
}
