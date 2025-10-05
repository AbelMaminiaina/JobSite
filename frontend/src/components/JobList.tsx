import { useState, useRef, useEffect } from 'react'
import { Bookmark } from 'lucide-react'
import JobCard from './JobCard'
import JobDetail from './JobDetail'
import { useJobs } from '../hooks/useJobs'
import { mapApiJobToFrontend } from '../utils/mappers'
import type { FrontendJob } from '../utils/mappers'

interface JobListProps {
  searchQuery: string
  location: string
}

const JobList = ({ searchQuery: _searchQuery, location: _location }: JobListProps) => {
  const { jobs: apiJobs, companies, loading, error } = useJobs()
  const [selectedJob, setSelectedJob] = useState<string | null>(null)
  const detailContainerRef = useRef<HTMLDivElement>(null)

  const jobs: FrontendJob[] = apiJobs.map(job =>
    mapApiJobToFrontend(job, job.company)
  )

  // Select first job by default when jobs are loaded
  useEffect(() => {
    if (jobs.length > 0 && !selectedJob) {
      setSelectedJob(jobs[0].id)
    }
  }, [jobs, selectedJob])

  useEffect(() => {
    if (detailContainerRef.current && selectedJob) {
      detailContainerRef.current.scrollTop = 0
    }
  }, [selectedJob])

  if (loading) {
    return (
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6">
        <div className="flex justify-center items-center h-64">
          <div className="text-gray-500">Chargement des offres d'emploi...</div>
        </div>
      </div>
    )
  }

  if (error) {
    return (
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6">
        <div className="flex justify-center items-center h-64">
          <div className="text-red-500">Erreur: {error}</div>
        </div>
      </div>
    )
  }

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6">
      <div className="grid grid-cols-1 lg:grid-cols-6 gap-6">
        <div className="hidden lg:block lg:col-span-4 sticky top-6 h-[calc(100vh-3rem)]">
          {selectedJob && (
            <div className="h-full flex flex-col">
              <div ref={detailContainerRef} className="flex-1 overflow-y-auto">
                <JobDetail job={jobs.find(j => j.id === selectedJob)!} />
              </div>
              <div className="bg-white border-t border-gray-200 p-4 flex items-center justify-center space-x-4 shadow-lg">
                <button className="p-2 hover:bg-gray-100 rounded-full">
                  <Bookmark size={22} />
                </button>
                <button className="flex-1 bg-black text-white font-medium py-3 px-6 rounded-lg hover:bg-gray-800 transition text-sm">
                  Postuler sur le site de l'employeur
                </button>
              </div>
            </div>
          )}
        </div>
        <div className="lg:col-span-2 space-y-2">
          {jobs.map((job) => (
            <JobCard
              key={job.id}
              job={job}
              isSelected={selectedJob === job.id}
              onClick={() => setSelectedJob(job.id)}
            />
          ))}
        </div>
      </div>
    </div>
  )
}

export default JobList
