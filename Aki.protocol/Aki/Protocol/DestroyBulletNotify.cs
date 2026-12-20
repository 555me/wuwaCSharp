using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DestroyBulletNotify)]
public sealed class DestroyBulletNotify : IMessage<DestroyBulletNotify>, IMessage, IEquatable<DestroyBulletNotify>, IDeepCloneable<DestroyBulletNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CombatCommonFieldNumber = 5;

	private CombatCommon combatCommon_;

	public const int HandleFieldNumber = 12;

	private ActiveBulletHandle handle_;

	public const int IsCreateSubBulletFieldNumber = 9;

	private bool isCreateSubBullet_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatCommon CombatCommon
	{
		get
		{
			return combatCommon_;
		}
		set
		{
			combatCommon_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActiveBulletHandle Handle
	{
		get
		{
			return handle_;
		}
		set
		{
			handle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsCreateSubBullet
	{
		get
		{
			return isCreateSubBullet_;
		}
		set
		{
			isCreateSubBullet_ = value;
		}
	}

	public static DestroyBulletNotify Create()
	{
		return new DestroyBulletNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DestroyBulletNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DestroyBulletNotify(DestroyBulletNotify other)
		: this()
	{
		combatCommon_ = ((other.combatCommon_ != null) ? other.combatCommon_.Clone() : null);
		handle_ = ((other.handle_ != null) ? other.handle_.Clone() : null);
		isCreateSubBullet_ = other.isCreateSubBullet_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DestroyBulletNotify Clone()
	{
		return new DestroyBulletNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DestroyBulletNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DestroyBulletNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(CombatCommon, other.CombatCommon))
		{
			return false;
		}
		if (!object.Equals(Handle, other.Handle))
		{
			return false;
		}
		if (IsCreateSubBullet != other.IsCreateSubBullet)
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
		if (combatCommon_ != null)
		{
			num ^= CombatCommon.GetHashCode();
		}
		if (handle_ != null)
		{
			num ^= Handle.GetHashCode();
		}
		if (IsCreateSubBullet)
		{
			num ^= IsCreateSubBullet.GetHashCode();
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
		if (combatCommon_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)CombatCommon);
		}
		if (IsCreateSubBullet)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsCreateSubBullet);
		}
		if (handle_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)Handle);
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
		if (combatCommon_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatCommon);
		}
		if (handle_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Handle);
		}
		if (IsCreateSubBullet)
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
	public void MergeFrom(DestroyBulletNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.combatCommon_ != null)
		{
			if (combatCommon_ == null)
			{
				CombatCommon = new CombatCommon();
			}
			CombatCommon.MergeFrom(other.CombatCommon);
		}
		if (other.handle_ != null)
		{
			if (handle_ == null)
			{
				Handle = new ActiveBulletHandle();
			}
			Handle.MergeFrom(other.Handle);
		}
		if (other.IsCreateSubBullet)
		{
			IsCreateSubBullet = other.IsCreateSubBullet;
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
			case 42u:
				if (combatCommon_ == null)
				{
					CombatCommon = new CombatCommon();
				}
				input.ReadMessage((IMessage)(object)CombatCommon);
				break;
			case 72u:
				IsCreateSubBullet = input.ReadBool();
				break;
			case 98u:
				if (handle_ == null)
				{
					Handle = new ActiveBulletHandle();
				}
				input.ReadMessage((IMessage)(object)Handle);
				break;
			}
		}
	}
}
