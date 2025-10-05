import { Bookmark, Star } from 'lucide-react'
import type { Job } from '../types/job'

interface JobCardProps {
  job: Job
  isSelected: boolean
  onClick: () => void
}

const JobCard = ({ job, isSelected, onClick }: JobCardProps) => {

  return (
    <div
      onClick={onClick}
      className={`bg-white rounded-lg border p-4 cursor-pointer transition-all ${
        isSelected ? 'border-teal-500 shadow-md' : 'border-gray-200 hover:shadow-md'
      }`}
    >
      <div className="flex justify-between items-start">
        <div className="flex space-x-3 flex-1">
          <div className="w-10 h-10 bg-blue-900 rounded flex items-center justify-center text-white font-bold flex-shrink-0 text-xs">
            {job.logo}
          </div>
          <div className="flex-1">
            <div className="flex items-center space-x-2 mb-1">
              <h3 className="font-semibold text-gray-900 text-sm">{job.company}</h3>
              {job.rating > 0 && (
                <div className="flex items-center space-x-1">
                  <Star size={14} className="fill-yellow-400 text-yellow-400" />
                  <span className="text-xs font-medium">{job.rating}</span>
                </div>
              )}
            </div>
            <h2 className="text-base font-semibold text-gray-900 mb-1">{job.title}</h2>
            <p className="text-gray-600 text-xs mb-1">{job.location}</p>
            {job.salary && (
              <p className="text-gray-600 text-xs mb-1">{job.salary}</p>
            )}
            {job.easyApply && (
              <div className="inline-flex items-center space-x-1 text-teal-600 text-xs mb-1">
                <svg width="14" height="14" viewBox="0 0 16 16" fill="currentColor">
                  <path d="M8 0L10.5 5.5L16 6.5L12 10.5L13 16L8 13L3 16L4 10.5L0 6.5L5.5 5.5L8 0Z"/>
                </svg>
                <span className="font-medium">Candidature facile</span>
              </div>
            )}
            <div className="flex items-center space-x-2 text-xs">
              {job.sponsored && (
                <span className="text-gray-500">Sponsorisé</span>
              )}
              <span className="text-gray-500">{job.postedTime}</span>
            </div>
          </div>
        </div>
        <button className="p-1 hover:bg-gray-100 rounded-full flex-shrink-0">
          <Bookmark size={18} className="text-gray-600" />
        </button>
      </div>
    </div>
  )
}

export default JobCard
