using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AchievementProgress : IMessage<AchievementProgress>, IMessage, IEquatable<AchievementProgress>, IDeepCloneable<AchievementProgress>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurProgressFieldNumber = 1;

	private int curProgress_;

	public const int TotalProgressFieldNumber = 2;

	private int totalProgress_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurProgress
	{
		get
		{
			return curProgress_;
		}
		set
		{
			curProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalProgress
	{
		get
		{
			return totalProgress_;
		}
		set
		{
			totalProgress_ = value;
		}
	}

	public static AchievementProgress Create()
	{
		return new AchievementProgress();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementProgress()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementProgress(AchievementProgress other)
		: this()
	{
		curProgress_ = other.curProgress_;
		totalProgress_ = other.totalProgress_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementProgress Clone()
	{
		return new AchievementProgress(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AchievementProgress);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AchievementProgress other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurProgress != other.CurProgress)
		{
			return false;
		}
		if (TotalProgress != other.TotalProgress)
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
		if (CurProgress != 0)
		{
			num ^= CurProgress.GetHashCode();
		}
		if (TotalProgress != 0)
		{
			num ^= TotalProgress.GetHashCode();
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
		if (CurProgress != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CurProgress);
		}
		if (TotalProgress != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TotalProgress);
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
		if (CurProgress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurProgress);
		}
		if (TotalProgress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalProgress);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AchievementProgress other)
	{
		if (other != null)
		{
			if (other.CurProgress != 0)
			{
				CurProgress = other.CurProgress;
			}
			if (other.TotalProgress != 0)
			{
				TotalProgress = other.TotalProgress;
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
				CurProgress = input.ReadInt32();
				break;
			case 16u:
				TotalProgress = input.ReadInt32();
				break;
			}
		}
	}
}
