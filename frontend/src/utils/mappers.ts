import type { Job as ApiJob, Company as ApiCompany } from '../services/api';
import type { Job as FrontendJob } from '../types/job';

export type { FrontendJob };

// Helper function to calculate time difference
function getPostedTime(postedDate: string): string {
  const posted = new Date(postedDate);
  const now = new Date();
  const diffMs = now.getTime() - posted.getTime();
  const diffHours = Math.floor(diffMs / (1000 * 60 * 60));
  const diffDays = Math.floor(diffHours / 24);

  if (diffHours < 24) {
    return `${diffHours}h`;
  } else if (diffDays < 30) {
    return `${diffDays}j`;
  } else {
    return '30j+';
  }
}

// Helper to extract qualifications from description
function extractQualifications(description: string): { name: string; matched: boolean }[] {
  const techKeywords = [
    '.NET', 'Vue.js', 'React', 'Angular', 'Java', 'Spring Boot',
    'Node.js', 'Python', 'C++', 'JavaScript', 'TypeScript',
    'Docker', 'Kubernetes', 'AWS', 'Azure', 'SQL', 'MongoDB',
    'Agile', 'Scrum', 'Git', 'DevOps', 'REST API'
  ];

  const found: { name: string; matched: boolean }[] = [];

  techKeywords.forEach(keyword => {
    if (description.toLowerCase().includes(keyword.toLowerCase())) {
      found.push({ name: keyword, matched: true });
    }
  });

  // Limit to 4 qualifications
  return found.slice(0, 4);
}

// Extract company info from company data
function extractCompanyInfo(company?: ApiCompany): FrontendJob['companyInfo'] {
  if (!company) {
    return {
      size: 'Non spécifié',
      founded: 'Non spécifié',
      type: 'Non spécifié',
      industry: 'Non spécifié',
      sector: 'Non spécifié',
      revenue: 'Non spécifié'
    };
  }

  // Determine company size based on industry keywords or default
  let size = 'De 1 001 à 5 000 employés';
  if (company.name.includes('BNP') || company.name.includes('Société Générale') ||
      company.name.includes('Airbus') || company.name.includes('Thales')) {
    size = 'Plus de 10 000 employés';
  }

  // Determine founded year based on known companies or default
  const foundedYears: Record<string, string> = {
    'Hays': '1978',
    'Dassault': '1981',
    'Capgemini': '1967',
    'Sopra Steria': '1968',
    'Thales': '1893',
    'Atos': '1997',
    'Orange': '2006',
    'Accenture': '1989',
    'Airbus': '1970',
    'BNP Paribas': '1822',
    'Société Générale': '1864',
    'QualNet': '2005'
  };

  let founded = '1990';
  for (const [key, year] of Object.entries(foundedYears)) {
    if (company.name.includes(key)) {
      founded = year;
      break;
    }
  }

  return {
    size,
    founded,
    type: 'Entreprise cotée en bourse',
    industry: company.industry,
    sector: company.industry,
    revenue: size.includes('10 000') ? '5 Mds € et plus' : 'Ne sait pas / non applicable'
  };
}

export function mapApiJobToFrontend(apiJob: ApiJob, company?: ApiCompany): FrontendJob {
  // Split description into paragraphs
  const descriptionParts = apiJob.description.split('\n').filter(p => p.trim());

  // Create logo from company name (first letters)
  const logo = company?.name
    .split(' ')
    .map(word => word[0])
    .join('')
    .toUpperCase()
    .slice(0, 4) || 'N/A';

  return {
    id: apiJob.id,
    company: company?.name || 'Unknown Company',
    logo,
    rating: company?.rating || 0,
    title: apiJob.title,
    location: apiJob.location,
    salary: apiJob.salaryRange || '',
    easyApply: Math.random() > 0.3, // Random for now, can be added to API later
    sponsored: Math.random() > 0.5, // Random for now
    postedTime: getPostedTime(apiJob.postedDate),
    description: descriptionParts,
    qualifications: extractQualifications(apiJob.description),
    companyInfo: extractCompanyInfo(company)
  };
}
