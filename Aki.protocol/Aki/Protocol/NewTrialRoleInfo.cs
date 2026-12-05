using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewTrialRoleInfo : IMessage<NewTrialRoleInfo>, IMessage, IEquatable<NewTrialRoleInfo>, IDeepCloneable<NewTrialRoleInfo>, IBufferMessage
{
	private static readonly MessageParser<NewTrialRoleInfo> _parser = new MessageParser<NewTrialRoleInfo>((Func<NewTrialRoleInfo>)(() => new NewTrialRoleInfo()));

	private UnknownFieldSet _unknownFields;

	public const int TrialRoleIdFieldNumber = 1;

	private int trialRoleId_;

	public const int WorldLvFieldNumber = 2;

	private int worldLv_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NewTrialRoleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TrialRoleId
	{
		get
		{
			return trialRoleId_;
		}
		set
		{
			trialRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WorldLv
	{
		get
		{
			return worldLv_;
		}
		set
		{
			worldLv_ = value;
		}
	}

	public static NewTrialRoleInfo Create()
	{
		return new NewTrialRoleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTrialRoleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTrialRoleInfo(NewTrialRoleInfo other)
		: this()
	{
		trialRoleId_ = other.trialRoleId_;
		worldLv_ = other.worldLv_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTrialRoleInfo Clone()
	{
		return new NewTrialRoleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTrialRoleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTrialRoleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TrialRoleId != other.TrialRoleId)
		{
			return false;
		}
		if (WorldLv != other.WorldLv)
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
		if (TrialRoleId != 0)
		{
			num ^= TrialRoleId.GetHashCode();
		}
		if (WorldLv != 0)
		{
			num ^= WorldLv.GetHashCode();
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
		if (TrialRoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TrialRoleId);
		}
		if (WorldLv != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(WorldLv);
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
		if (TrialRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrialRoleId);
		}
		if (WorldLv != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WorldLv);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTrialRoleInfo other)
	{
		if (other != null)
		{
			if (other.TrialRoleId != 0)
			{
				TrialRoleId = other.TrialRoleId;
			}
			if (other.WorldLv != 0)
			{
				WorldLv = other.WorldLv;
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
				TrialRoleId = input.ReadInt32();
				break;
			case 16u:
				WorldLv = input.ReadInt32();
				break;
			}
		}
	}
}
