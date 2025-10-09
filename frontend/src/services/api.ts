const API_BASE_URL = 'http://localhost:5135/api';

export interface Job {
  id: string;
  title: string;
  description: string;
  location: string;
  salaryRange: string;
  postedDate: string;
  expirationDate: string;
  companyId: string;
  status: number;
  createdAt: string;
  updatedAt: string;
}

export interface Company {
  id: string;
  name: string;
  industry: string;
  location: string;
  description: string;
  website: string;
  rating: number;
  createdAt: string;
  updatedAt: string;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  userId: string;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
  expiresAt: string;
}

class ApiService {
  private token: string | null = null;

  setToken(token: string) {
    this.token = token;
    localStorage.setItem('token', token);
  }

  getToken(): string | null {
    if (!this.token) {
      this.token = localStorage.getItem('token');
    }
    return this.token;
  }

  clearToken() {
    this.token = null;
    localStorage.removeItem('token');
  }

  private async request<T>(
    endpoint: string,
    options: RequestInit = {}
  ): Promise<T> {
    const url = `${API_BASE_URL}${endpoint}`;
    const headers: Record<string, string> = {
      'Content-Type': 'application/json',
      ...(options.headers as Record<string, string>),
    };

    const token = this.getToken();
    if (token) {
      headers['Authorization'] = `Bearer ${token}`;
    }

    const response = await fetch(url, {
      ...options,
      headers,
    });

    if (!response.ok) {
      const error = await response.json().catch(() => ({ message: 'An error occurred' }));
      throw new Error(error.message || `HTTP error! status: ${response.status}`);
    }

    return response.json();
  }

  // Auth endpoints
  async login(credentials: LoginRequest): Promise<AuthResponse> {
    const response = await this.request<AuthResponse>('/auth/login', {
      method: 'POST',
      body: JSON.stringify(credentials),
    });
    this.setToken(response.token);
    return response;
  }

  async register(data: any): Promise<AuthResponse> {
    const response = await this.request<AuthResponse>('/auth/register', {
      method: 'POST',
      body: JSON.stringify(data),
    });
    this.setToken(response.token);
    return response;
  }

  async googleLogin(idToken: string): Promise<AuthResponse> {
    const response = await this.request<AuthResponse>('/auth/google-login', {
      method: 'POST',
      body: JSON.stringify({ idToken }),
    });
    this.setToken(response.token);
    return response;
  }

  // Jobs endpoints
  async getJobs(page: number = 1, pageSize: number = 20): Promise<PagedResult<Job>> {
    return this.request<PagedResult<Job>>(`/jobs?page=${page}&pageSize=${pageSize}`);
  }

  async getJobById(id: string): Promise<Job> {
    return this.request<Job>(`/jobs/${id}`);
  }

  async searchJobs(query: string, location?: string): Promise<PagedResult<Job>> {
    const params = new URLSearchParams();
    if (query) params.append('query', query);
    if (location) params.append('location', location);

    return this.request<PagedResult<Job>>(`/jobs/search?${params.toString()}`);
  }

  // Companies endpoints
  async getCompanies(): Promise<Company[]> {
    return this.request<Company[]>('/companies');
  }

  async getCompanyById(id: string): Promise<Company> {
    return this.request<Company>(`/companies/${id}`);
  }

  // Applications endpoints
  async createApplication(jobId: string): Promise<any> {
    return this.request('/applications', {
      method: 'POST',
      body: JSON.stringify({ jobId }),
    });
  }

  // Reviews endpoints
  async getCompanyReviews(companyId: string): Promise<any[]> {
    return this.request<any[]>(`/reviews/company/${companyId}`);
  }
}

export const api = new ApiService();
