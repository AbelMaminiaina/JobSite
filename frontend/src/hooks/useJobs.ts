import { useState, useEffect } from 'react';
import { api } from '../services/api';
import type { Job, Company } from '../services/api';

interface JobWithCompany extends Job {
  company?: Company;
}

export const useJobs = () => {
  const [jobs, setJobs] = useState<JobWithCompany[]>([]);
  const [companies, setCompanies] = useState<Map<string, Company>>(new Map());
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchData = async () => {
      try {
        setLoading(true);

        // Fetch jobs and companies in parallel
        const [jobsResponse, companiesResponse] = await Promise.all([
          api.getJobs(1, 50),
          api.getCompanies()
        ]);

        // Create a map of companies for easy lookup
        const companyMap = new Map<string, Company>();
        companiesResponse.forEach(company => {
          companyMap.set(company.id, company);
        });

        // Attach company data to jobs
        const jobsWithCompany = jobsResponse.items.map(job => ({
          ...job,
          company: companyMap.get(job.companyId)
        }));

        setJobs(jobsWithCompany);
        setCompanies(companyMap);
        setError(null);
      } catch (err) {
        setError(err instanceof Error ? err.message : 'An error occurred');
        console.error('Error fetching jobs:', err);
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, []);

  return { jobs, companies, loading, error };
};
