export interface User {
  id: number;
  userName: string;
  email: string;
  lastLoginTime?: Date;
  createdAt: Date;
}

export interface CreateUserDto {
  userName: string;
  password: string;
  email: string;
}

export interface LoginDto {
  userName: string;
  password: string;
}

export interface AuthResponseDto {
  accessToken: string;
  refreshToken: string;
  expiresAt: Date;
  user: User;
}

export interface ChangePasswordDto {
  currentPassword: string;
  newPassword: string;
}