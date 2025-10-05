import { Bookmark, MoreVertical, Star, Check, X } from 'lucide-react'
import type { Job } from '../types/job'

interface JobDetailProps {
  job: Job
}

const JobDetail = ({ job }: JobDetailProps) => {

  return (
    <div className="bg-white rounded-lg border border-gray-200 shadow-sm">
      <div className="p-5 border-b border-gray-200">
        <div className="flex justify-between items-center mb-4">
          <div className="flex items-center space-x-3">
            <div className="w-12 h-12 bg-blue-900 rounded flex items-center justify-center text-white font-bold text-sm">
              {job.logo}
            </div>
            <div>
              <div className="flex items-center space-x-2">
                <h3 className="font-semibold text-gray-900 text-base">{job.company}</h3>
                {job.rating > 0 && (
                  <div className="flex items-center space-x-1">
                    <Star size={16} className="fill-yellow-400 text-yellow-400" />
                    <span className="text-sm font-medium">{job.rating}</span>
                  </div>
                )}
              </div>
            </div>
          </div>
          <div className="flex items-center space-x-2">
            <button className="bg-black text-white font-medium py-2 px-4 rounded-lg hover:bg-gray-800 transition whitespace-nowrap text-sm">
              Postuler sur le site de l'employeur
            </button>
            <button className="p-2 hover:bg-gray-100 rounded-full">
              <MoreVertical size={18} />
            </button>
            <button className="p-2 hover:bg-gray-100 rounded-full">
              <Bookmark size={18} />
            </button>
          </div>
        </div>
        <h2 className="text-xl font-bold text-gray-900 mb-2">{job.title}</h2>
        <p className="text-gray-600 text-sm mb-1">{job.location} · {job.salary}</p>
      </div>

      <div className="p-5">
        <h3 className="font-semibold text-gray-900 mb-4 text-base">Vos qualifications pour ce poste</h3>
        <div className="border border-teal-200 rounded-lg p-4 bg-teal-50">
          <p className="font-medium text-gray-900 mb-3 text-sm">Avez-vous l'une de ces qualifications ?</p>
          <div className="space-y-2">
            {job.qualifications.map((qual, index) => (
              <div key={index} className="flex items-center justify-between">
                <div className="flex items-center space-x-2">
                  <Check size={16} className="text-teal-600" />
                  <span className="text-gray-700 text-sm">{qual.name}</span>
                </div>
                <div className="flex space-x-1">
                  <button className="p-1 hover:bg-teal-100 rounded">
                    <Check size={14} className="text-teal-600" />
                  </button>
                  <button className="p-1 hover:bg-teal-100 rounded">
                    <X size={14} className="text-gray-400" />
                  </button>
                </div>
              </div>
            ))}
          </div>
          <button className="text-teal-600 font-medium mt-3 hover:underline text-sm">
            Voir plus ↓
          </button>
        </div>

        <div className="mt-5">
          {job.description.slice(0, 2).map((paragraph, index) => (
            <p key={index} className="text-gray-700 leading-relaxed mb-4 text-sm">
              {paragraph}
            </p>
          ))}

          {job.description.length > 2 && (
            <ul className="list-disc list-inside space-y-2 text-gray-700 mb-4">
              {job.description.slice(2).map((item, index) => (
                <li key={index} className="text-sm">{item}</li>
              ))}
            </ul>
          )}

          <button className="text-teal-600 font-medium hover:underline mb-5 text-sm">
            Voir plus ↓
          </button>

          <div className="border-t border-gray-200 pt-5">
            <h3 className="text-lg font-bold text-gray-900 mb-4">Échelle salariale de base</h3>
            <div className="bg-gray-50 border border-gray-200 rounded-lg p-4 mb-4">
              <p className="text-xl font-bold text-teal-600 mb-1">
                50 k € – 55 k € <span className="text-sm font-normal text-gray-600">/an (fourni par l'employeur)</span>
              </p>
            </div>
            <p className="text-sm text-gray-600 mb-5">
              <span className="inline-block mr-1">ℹ️</span>
              Si un employeur indique un salaire ou une échelle salariale pour son offre d'emploi, nous l'affichons sous la forme « Fourni par l'employeur ». Si une offre d'emploi ne fournit pas d'informations sur le salaire, JobSite affiche une estimation de JobSite si elle est disponible. Pour en savoir plus sur les estimations de JobSite, consultez notre page <a href="#" className="text-teal-600 hover:underline">FAQ</a>.
            </p>
          </div>

          <div className="border-t border-gray-200 pt-5">
            <h3 className="text-lg font-bold text-gray-900 mb-5">Présentation de l'entreprise</h3>

            <div className="grid grid-cols-2 gap-4 mb-4">
              <div>
                <p className="text-sm font-semibold text-gray-900 mb-1">Taille</p>
                <p className="text-sm text-gray-700">{job.companyInfo.size}</p>
              </div>
              <div>
                <p className="text-sm font-semibold text-gray-900 mb-1">Date de création</p>
                <p className="text-sm text-gray-700">{job.companyInfo.founded}</p>
              </div>
              <div>
                <p className="text-sm font-semibold text-gray-900 mb-1">Type</p>
                <p className="text-sm text-gray-700">{job.companyInfo.type}</p>
              </div>
              <div>
                <p className="text-sm font-semibold text-gray-900 mb-1">Filière</p>
                <p className="text-sm text-gray-700">{job.companyInfo.industry}</p>
              </div>
              <div>
                <p className="text-sm font-semibold text-gray-900 mb-1">Secteur</p>
                <p className="text-sm text-gray-700">{job.companyInfo.sector}</p>
              </div>
              <div>
                <p className="text-sm font-semibold text-gray-900 mb-1">Ch. d'affaires</p>
                <p className="text-sm text-gray-700">{job.companyInfo.revenue}</p>
              </div>
            </div>

            <p className="text-sm text-gray-600 mt-5 mb-5">
              <span className="inline-block mr-1">ℹ️</span>
              <span className="underline cursor-pointer">Transparence publicitaire</span>
            </p>
          </div>
        </div>
      </div>
    </div>
  )
}

export default JobDetail
