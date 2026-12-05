using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SkillCdGroupInfo : IMessage<SkillCdGroupInfo>, IMessage, IEquatable<SkillCdGroupInfo>, IDeepCloneable<SkillCdGroupInfo>, IBufferMessage
{
	private static readonly MessageParser<SkillCdGroupInfo> _parser = new MessageParser<SkillCdGroupInfo>((Func<SkillCdGroupInfo>)(() => new SkillCdGroupInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ShareGroupIdFieldNumber = 1;

	private int shareGroupId_;

	public const int SkillCdInfoFieldNumber = 2;

	private SkillCdInfo skillCdInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SkillCdGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShareGroupId
	{
		get
		{
			return shareGroupId_;
		}
		set
		{
			shareGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillCdInfo SkillCdInfo
	{
		get
		{
			return skillCdInfo_;
		}
		set
		{
			skillCdInfo_ = value;
		}
	}

	public static SkillCdGroupInfo Create()
	{
		return new SkillCdGroupInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillCdGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillCdGroupInfo(SkillCdGroupInfo other)
		: this()
	{
		shareGroupId_ = other.shareGroupId_;
		skillCdInfo_ = ((other.skillCdInfo_ != null) ? other.skillCdInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillCdGroupInfo Clone()
	{
		return new SkillCdGroupInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SkillCdGroupInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SkillCdGroupInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ShareGroupId != other.ShareGroupId)
		{
			return false;
		}
		if (!object.Equals(SkillCdInfo, other.SkillCdInfo))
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
		if (ShareGroupId != 0)
		{
			num ^= ShareGroupId.GetHashCode();
		}
		if (skillCdInfo_ != null)
		{
			num ^= SkillCdInfo.GetHashCode();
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
		if (ShareGroupId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ShareGroupId);
		}
		if (skillCdInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)SkillCdInfo);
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
		if (ShareGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShareGroupId);
		}
		if (skillCdInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkillCdInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SkillCdGroupInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ShareGroupId != 0)
		{
			ShareGroupId = other.ShareGroupId;
		}
		if (other.skillCdInfo_ != null)
		{
			if (skillCdInfo_ == null)
			{
				SkillCdInfo = new SkillCdInfo();
			}
			SkillCdInfo.MergeFrom(other.SkillCdInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				ShareGroupId = input.ReadInt32();
				break;
			case 18u:
				if (skillCdInfo_ == null)
				{
					SkillCdInfo = new SkillCdInfo();
				}
				input.ReadMessage((IMessage)(object)SkillCdInfo);
				break;
			}
		}
	}
}
