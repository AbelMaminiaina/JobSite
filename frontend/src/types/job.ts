export interface Job {
  id: string;
  company: string;
  logo: string;
  rating: number;
  title: string;
  location: string;
  salary: string;
  easyApply: boolean;
  sponsored: boolean;
  postedTime: string;
  description: string[];
  qualifications: { name: string; matched: boolean }[];
  companyInfo: {
    size: string;
    founded: string;
    type: string;
    industry: string;
    sector: string;
    revenue: string;
  };
}
