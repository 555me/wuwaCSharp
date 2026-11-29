using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SpringSignInfo : IMessage<SpringSignInfo>, IMessage, IEquatable<SpringSignInfo>, IDeepCloneable<SpringSignInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SpringSignActivityTasksFieldNumber = 1;

	private static readonly FieldCodec<ActivityTask> _repeated_springSignActivityTasks_codec = FieldCodec.ForMessage<ActivityTask>(10u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> springSignActivityTasks_ = new RepeatedField<ActivityTask>();

	public const int CanInviteFieldNumber = 2;

	private bool canInvite_;

	public const int DrawRolesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_drawRoles_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> drawRoles_ = new RepeatedField<int>();

	public const int SkinRewardFieldNumber = 4;

	private bool skinReward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> SpringSignActivityTasks => springSignActivityTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanInvite
	{
		get
		{
			return canInvite_;
		}
		set
		{
			canInvite_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DrawRoles => drawRoles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SkinReward
	{
		get
		{
			return skinReward_;
		}
		set
		{
			skinReward_ = value;
		}
	}

	public static SpringSignInfo Create()
	{
		return new SpringSignInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringSignInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringSignInfo(SpringSignInfo other)
		: this()
	{
		springSignActivityTasks_ = other.springSignActivityTasks_.Clone();
		canInvite_ = other.canInvite_;
		drawRoles_ = other.drawRoles_.Clone();
		skinReward_ = other.skinReward_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringSignInfo Clone()
	{
		return new SpringSignInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SpringSignInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SpringSignInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!springSignActivityTasks_.Equals(other.springSignActivityTasks_))
		{
			return false;
		}
		if (CanInvite != other.CanInvite)
		{
			return false;
		}
		if (!drawRoles_.Equals(other.drawRoles_))
		{
			return false;
		}
		if (SkinReward != other.SkinReward)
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
		num ^= ((object)springSignActivityTasks_).GetHashCode();
		if (CanInvite)
		{
			num ^= CanInvite.GetHashCode();
		}
		num ^= ((object)drawRoles_).GetHashCode();
		if (SkinReward)
		{
			num ^= SkinReward.GetHashCode();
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
		springSignActivityTasks_.WriteTo(ref output, _repeated_springSignActivityTasks_codec);
		if (CanInvite)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(CanInvite);
		}
		drawRoles_.WriteTo(ref output, _repeated_drawRoles_codec);
		if (SkinReward)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(SkinReward);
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
		num += springSignActivityTasks_.CalculateSize(_repeated_springSignActivityTasks_codec);
		if (CanInvite)
		{
			num += 2;
		}
		num += drawRoles_.CalculateSize(_repeated_drawRoles_codec);
		if (SkinReward)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SpringSignInfo other)
	{
		if (other != null)
		{
			springSignActivityTasks_.Add((IEnumerable<ActivityTask>)other.springSignActivityTasks_);
			if (other.CanInvite)
			{
				CanInvite = other.CanInvite;
			}
			drawRoles_.Add((IEnumerable<int>)other.drawRoles_);
			if (other.SkinReward)
			{
				SkinReward = other.SkinReward;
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
			case 10u:
				springSignActivityTasks_.AddEntriesFrom(ref input, _repeated_springSignActivityTasks_codec);
				break;
			case 16u:
				CanInvite = input.ReadBool();
				break;
			case 24u:
			case 26u:
				drawRoles_.AddEntriesFrom(ref input, _repeated_drawRoles_codec);
				break;
			case 32u:
				SkinReward = input.ReadBool();
				break;
			}
		}
	}
}
